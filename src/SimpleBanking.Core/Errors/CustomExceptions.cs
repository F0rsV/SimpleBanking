namespace SimpleBanking.Core.Errors
{
    public class EntityNotFoundException(string message) : Exception(message);
    public class DomainValidationException(string message) : Exception(message);
    public class DomainConflictException(string message) : Exception(message);
}
