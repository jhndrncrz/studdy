using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Studdy.Application.Common.Interfaces;
using Studdy.Application.Common.Models;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Application.Features.Users.UserMatches.Queries.GetUserMatches;

public class GetUserMatchesHandler : IRequestHandler<GetUserMatchesQuery, Result<GetUserMatchesResponse>>
{
    private readonly IStuddyDbContext _context;

    public GetUserMatchesHandler(IStuddyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetUserMatchesResponse>> Handle(
        GetUserMatchesQuery request,
        CancellationToken cancellationToken)
    {
        var query = _context.UserMatches
            .Include(m => m.Initiator)
            .Include(m => m.Target)
            .Where(m => m.InitiatorId == request.UserId || m.TargetId == request.UserId);

        if (request.Status.HasValue)
        {
            query = query.Where(m => m.Status == request.Status.Value);
        }

        var matches = await query
            .Select(m => new UserMatchDto(
                m.Id,
                m.InitiatorId,
                m.TargetId,
                m.Status.ToString(),
                m.MatchedAt,
                m.CreatedAt,
                new UserDto(
                    m.Initiator.Id,
                    m.Initiator.Username,
                    m.Initiator.FirstName,
                    m.Initiator.LastName,
                    m.Initiator.StudyField,
                    m.Initiator.University
                ),
                new UserDto(
                    m.Target.Id,
                    m.Target.Username,
                    m.Target.FirstName,
                    m.Target.LastName,
                    m.Target.StudyField,
                    m.Target.University
                )
            ))
            .ToListAsync(cancellationToken);

        var response = new GetUserMatchesResponse(matches);
        return Result<GetUserMatchesResponse>.Success(response);
    }
}
