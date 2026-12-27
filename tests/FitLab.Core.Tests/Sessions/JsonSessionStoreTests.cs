using FitLab.Core.Audiology;
using FitLab.Core.HearingAid;
using FitLab.Core.Sessions;

namespace FitLab.Core.Tests.Sessions;

public sealed class JsonSessionStoreTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("fitlab-tests").FullName;
    private readonly JsonSessionStore _store = new();

    private string SessionPath => Path.Combine(_folder, "session.fitlab.json");

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public async Task A_saved_session_loads_unchanged()
    {
        var token = TestContext.Current.CancellationToken;
        var session = new FittingSession(
            new Patient("Zoë Example", new DateOnly(1950, 2, 28), "Prefers \"soft\" sounds"),
            new Audiogram(new EarAudiogram([10, 15, 20, 35, 45, 55, 60, 65]), EarAudiogram.Flat(30)),
            "nal-r",
            HearingAidSettings.Default.With(
                Ear.Left, EarSettings.Default.WithBand(2, new BandSettings { GainDb = 12.5, CompressionRatio = 2.1 })));

        await _store.SaveAsync(SessionPath, session, token);

        Assert.Equal(session, await _store.LoadAsync(SessionPath, token));
        Assert.Single(Directory.GetFiles(_folder));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("""{ "formatVersion": 1, "session": null }""")]
    [InlineData("""{ "formatVersion": 99, "session": null }""")]
    public async Task Invalid_files_are_reported_clearly(string contents)
    {
        var token = TestContext.Current.CancellationToken;
        await File.WriteAllTextAsync(SessionPath, contents, token);

        await Assert.ThrowsAsync<SessionStoreException>(() => _store.LoadAsync(SessionPath, token));
    }

    [Fact]
    public async Task Out_of_range_values_in_a_file_are_rejected()
    {
        var token = TestContext.Current.CancellationToken;
        var session = new FittingSession(
            Patient.Empty, new Audiogram(EarAudiogram.Flat(37), EarAudiogram.Flat(0)), "nal-r", HearingAidSettings.Default);
        await _store.SaveAsync(SessionPath, session, token);
        var json = await File.ReadAllTextAsync(SessionPath, token);
        await File.WriteAllTextAsync(SessionPath, json.Replace("37", "500"), token);

        await Assert.ThrowsAsync<SessionStoreException>(() => _store.LoadAsync(SessionPath, token));
    }

    [Fact]
    public async Task A_missing_file_is_reported_clearly() =>
        await Assert.ThrowsAsync<SessionStoreException>(
            () => _store.LoadAsync(SessionPath, TestContext.Current.CancellationToken));
}
