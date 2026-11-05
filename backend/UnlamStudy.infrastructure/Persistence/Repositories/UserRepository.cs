using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        _context.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default) =>
        await _context.Users.AddAsync(user, cancellationToken);

    public void Update(User user) => _context.Users.Update(user);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.Users.CountAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetTopByReputationAsync(
        int take,
        CancellationToken cancellationToken = default) =>
        await _context.Users
            .AsNoTracking()
            .Where(user => user.ReputationPoints > 0)
            .OrderByDescending(user => user.ReputationPoints)
            .ThenBy(user => user.FullName)
            .Take(take)
            .ToListAsync(cancellationToken);
}
