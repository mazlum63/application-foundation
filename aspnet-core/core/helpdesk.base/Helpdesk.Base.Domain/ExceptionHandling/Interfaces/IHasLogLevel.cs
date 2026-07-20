using Microsoft.Extensions.Logging;

namespace Helpdesk.Base.Domain.ExceptionHandling.Interfaces;

public interface IHasLogLevel
{
    public LogLevel LogLevel { get; }
}