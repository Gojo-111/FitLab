using System.Text.Json;

namespace FitLab.Core.Sessions;

/// <summary>Stores a session as an indented JSON file.</summary>
public sealed class JsonSessionStore : ISessionStore
{
    private const int CurrentFormatVersion = 1;

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    public async Task SaveAsync(string path, FittingSession session, CancellationToken cancellationToken = default)
    {
        // Writing to a second file first means a crash or full disk cannot destroy the previous save.
        var temporaryPath = path + ".tmp";
        try
        {
            await using (var stream = File.Create(temporaryPath))
            {
                var file = new SessionFile(CurrentFormatVersion, session);
                await JsonSerializer.SerializeAsync(stream, file, Options, cancellationToken);
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new SessionStoreException($"Could not save the session: {exception.Message}", exception);
        }
    }

    public async Task<FittingSession> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var stream = File.OpenRead(path);
            var file = await JsonSerializer.DeserializeAsync<SessionFile>(stream, Options, cancellationToken);
            return file switch
            {
                { FormatVersion: CurrentFormatVersion } => file.Session,
                { FormatVersion: var version } =>
                    throw new SessionStoreException($"Session format version {version} is not supported."),
                null => throw new SessionStoreException("The session file is empty."),
            };
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new SessionStoreException($"Could not open the session: {exception.Message}", exception);
        }
        catch (Exception exception) when (exception is JsonException or ArgumentException)
        {
            throw new SessionStoreException("This is not a valid FitLab session file.", exception);
        }
    }

    private sealed record SessionFile(int FormatVersion, FittingSession Session);
}
