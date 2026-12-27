using FitLab.Core.Sessions;

namespace FitLab.App.Tests.Fakes;

internal sealed class InMemorySessionStore : ISessionStore
{
    private readonly Dictionary<string, FittingSession> _sessions = [];

    public Task SaveAsync(string path, FittingSession session, CancellationToken cancellationToken = default)
    {
        _sessions[path] = session;
        return Task.CompletedTask;
    }

    public Task<FittingSession> LoadAsync(string path, CancellationToken cancellationToken = default) =>
        _sessions.TryGetValue(path, out var session)
            ? Task.FromResult(session)
            : throw new SessionStoreException("Not found.");
}
