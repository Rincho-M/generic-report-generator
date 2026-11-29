namespace GenericReportGenerator.Infrastructure.Common.Exceptions;

/// <summary>
/// Base class for domain exceptions about a requested entity that does not exist.
/// </summary>
public abstract class NotFoundException(string message) : DomainException(message);
