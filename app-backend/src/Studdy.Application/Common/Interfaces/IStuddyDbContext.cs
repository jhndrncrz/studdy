using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Studdy.Domain.Features.Users;
using Studdy.Domain.Features.Users.UserMatches;

namespace Studdy.Application.Common.Interfaces;

public interface IStuddyDbContext
{
    DbSet<User> Users { get; }
    DbSet<UserMatch> UserMatches { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
