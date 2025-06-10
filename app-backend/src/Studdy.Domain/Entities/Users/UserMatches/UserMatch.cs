using System;
using Studdy.Domain.Common;

namespace Studdy.Domain.Features.Users.UserMatches;

public class UserMatch : BaseEntity
{
    public Guid InitiatorId { get; set; }
    public Guid TargetId { get; set; }
    public UserMatchStatus Status { get; set; } = UserMatchStatus.Pending;
    public DateTime? MatchedAt { get; set; }
    
    // Navigation properties
    public User Initiator { get; set; } = null!;
    public User Target { get; set; } = null!;
}
