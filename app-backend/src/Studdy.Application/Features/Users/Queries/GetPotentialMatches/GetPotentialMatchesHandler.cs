using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Studdy.Application.Common.Interfaces;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Queries.GetPotentialMatches;

public class GetPotentialMatchesHandler : IRequestHandler<GetPotentialMatchesQuery, Result<PagedResult<PotentialMatchDto>>>
{
    private readonly IStuddyDbContext _context;

    public GetPotentialMatchesHandler(IStuddyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedResult<PotentialMatchDto>>> Handle(
        GetPotentialMatchesQuery request,
        CancellationToken cancellationToken)
    {
        // Get users that current user hasn't matched with yet
        var alreadyMatchedUserIds = await _context.UserMatches
            .Where(m => m.InitiatorId == request.UserId || m.TargetId == request.UserId)
            .Select(m => m.InitiatorId == request.UserId ? m.TargetId : m.InitiatorId)
            .ToListAsync(cancellationToken);

        var query = _context.Users
            .Where(u => u.Id != request.UserId && 
                       u.IsActive && 
                       !alreadyMatchedUserIds.Contains(u.Id));

        var totalCount = await query.CountAsync(cancellationToken);

        var users = await query
            .Skip(request.PagedRequest.Skip)
            .Take(request.PagedRequest.Take)
            .Select(u => new PotentialMatchDto(
                u.Id,
                u.Username,
                u.FirstName,
                u.LastName,
                u.Bio,
                u.StudyField,
                u.University,
                u.Age
            ))
            .ToListAsync(cancellationToken);

        var pagedResult = new PagedResult<PotentialMatchDto>(
            users,
            totalCount,
            request.PagedRequest.PageNumber,
            request.PagedRequest.PageSize
        );

        return Result<PagedResult<PotentialMatchDto>>.Success(pagedResult);
    }
}
