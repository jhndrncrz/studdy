using System;
using System.Collections.Generic;
using Studdy.Domain.Common;

#nullable enable

namespace Studdy.Domain.Features.Users;

public class User : BaseEntity
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? StudyField { get; set; }
    public string? University { get; set; }
    public int Age { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    
    // Navigation properties
    public ICollection<UserMatches.UserMatch> InitiatedMatches { get; set; } = new List<UserMatches.UserMatch>();
    public ICollection<UserMatches.UserMatch> ReceivedMatches { get; set; } = new List<UserMatches.UserMatch>();
}
