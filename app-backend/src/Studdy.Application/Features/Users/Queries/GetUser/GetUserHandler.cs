using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Studdy.Application.Common.Interfaces;
using Studdy.Application.Common.Models;

namespace Studdy.Application.Features.Users.Queries.GetUser;

public class GetUserHandler : IRequestHandler<GetUserQuery, Result<GetUserResponse>>
{
    private readonly IStuddyDbContext _context;

    public GetUserHandler(IStuddyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<GetUserResponse>> Handle(
        GetUserQuery request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user == null)
        {
            return Result<GetUserResponse>.Failure("User not found");
        }

        var response = new GetUserResponse(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Bio,
            user.StudyField,
            user.University,
            user.Age,
            user.CreatedAt
        );

        return Result<GetUserResponse>.Success(response);
    }
}
