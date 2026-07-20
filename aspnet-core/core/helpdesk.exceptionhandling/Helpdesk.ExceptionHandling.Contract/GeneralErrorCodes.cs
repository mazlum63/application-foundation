namespace Helpdesk.ExceptionHandling.Contract;

public class GeneralErrorCodes
{
    private const string Base = "ExceptionHandling__";
    public const string Default = $"{Base}Default";
    public const string NotFound = $"{Base}NotFound";
    public const string InvalidRequest = $"{Base}InvalidRequest";
    public const string Concurrency = $"{Base}Concurrency";
}
