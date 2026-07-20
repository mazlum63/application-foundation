using Helpdesk.Base.Domain.ExceptionHandling.Interfaces;
using Microsoft.Extensions.Logging;

namespace Helpdesk.ExceptionHandling.Contract.Exceptions;

public class DomainException(
    string? code = null,
    string? message = null,
    string? details = null,
    Exception? innerException = null,
    LogLevel logLevel = LogLevel.Warning
        ) : Exception(message, innerException),
        IHasCode,
        IHasDetails,
        IHasLogLevel
{
    public string? Code { get; set; } = code;

    public override string Message { get; } = message ?? string.Empty;

    public string? Details { get; set; } = details;

    public LogLevel LogLevel { get; set; } = logLevel;

    public DomainException WithData(string name, object value)
    {
        Data[name] = value;
        return this;
    }
}