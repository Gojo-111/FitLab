namespace FitLab.Core.Sessions;

public interface ISessionStore
{
    /// <exception cref="SessionStoreException">The file could not be written.</exception>
    Task SaveAsync(string path, FittingSession session, CancellationToken cancellationToken = default);

    /// <exception cref="SessionStoreException">The file is missing, unreadable or not a valid session.</exception>
    Task<FittingSession> LoadAsync(string path, CancellationToken cancellationToken = default);
}
