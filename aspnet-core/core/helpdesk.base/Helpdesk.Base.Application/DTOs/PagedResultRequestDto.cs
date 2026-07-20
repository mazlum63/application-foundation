using Helpdesk.Base.Domain.Attributes;

namespace Helpdesk.Base.Application.DTOs;

public class PagedResultRequestDto
{
    [HelpdeskRange(0, int.MaxValue)]
    public int PageNumber { get; set; }
    [HelpdeskRange(0, int.MaxValue)]
    public int TakeCount { get; set; }
}