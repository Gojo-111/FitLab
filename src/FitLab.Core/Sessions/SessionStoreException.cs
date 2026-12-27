namespace FitLab.Core.Sessions;

public sealed class SessionStoreException(string message, Exception? innerException = null)
    : Exception(message, innerException);
