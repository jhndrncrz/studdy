using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Studdy.Application.Common.Interfaces;
using Studdy.Application.Common.Models;
using Studdy.Domain.Features.Users;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Application.Features.Users.UserMatches.Commands.CreateUserMatch;

public class CreateUserMatchHandler : IRequestHandler<CreateUserMatchCommand, Result<CreateUserMatchResponse>>
{
    private readonly IStuddyDbContext _context;

    public CreateUserMatchHandler(IStuddyDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CreateUserMatchResponse>> Handle(
        CreateUserMatchCommand request,
        CancellationToken cancellationToken)
    {
        // Check if users exist
        var initiator = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.InitiatorId, cancellationToken);
        var target = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == request.TargetId, cancellationToken);

        if (initiator == null || target == null)
        {
            return Result<CreateUserMatchResponse>.Failure("One or both users not found");
        }

        // Check if match already exists
        var existingMatch = await _context.UserMatches
            .FirstOrDefaultAsync(m => 
                (m.InitiatorId == request.InitiatorId && m.TargetId == request.TargetId) ||
                (m.InitiatorId == request.TargetId && m.TargetId == request.InitiatorId),
                cancellationToken);

        if (existingMatch != null)
        {
            return Result<CreateUserMatchResponse>.Failure("Match already exists");
        }

        // Check if target has already matched with initiator
        var reverseMatch = await _context.UserMatches
            .FirstOrDefaultAsync(m => 
                m.InitiatorId == request.TargetId && 
                m.TargetId == request.InitiatorId &&
                m.Status == UserMatchStatus.Pending,
                cancellationToken);

        bool isMutualMatch = false;

        if (reverseMatch != null)
        {
            // It's a mutual match!
            reverseMatch.Status = UserMatchStatus.Mutual;
            reverseMatch.MatchedAt = DateTime.UtcNow;
            reverseMatch.UpdatedAt = DateTime.UtcNow;
            isMutualMatch = true;
        }

        // Create the new match
        var match = new UserMatch
        {
            InitiatorId = request.InitiatorId,
            TargetId = request.TargetId,
            Status = isMutualMatch ? UserMatchStatus.Mutual : UserMatchStatus.Pending,
            MatchedAt = isMutualMatch ? DateTime.UtcNow : null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UserMatches.Add(match);
        await _context.SaveChangesAsync(cancellationToken);

        var response = new CreateUserMatchResponse(match.Id, isMutualMatch);
        return Result<CreateUserMatchResponse>.Success(response);
    }
}
