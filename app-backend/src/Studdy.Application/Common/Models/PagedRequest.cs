namespace Studdy.Application.Common.Models;

public record PagedRequest(
    int PageNumber = 1,
    int PageSize = 10
)
{
    public int Skip => (PageNumber - 1) * PageSize;
    public int Take => PageSize;
}
