using Microsoft.EntityFrameworkCore;
using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Infrastructure.Persistence;

namespace UnlamStudy.Infrastructure.Persistence.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly ApplicationDbContext _context;

    public SubjectRepository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public Task<Subject?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _context.Subjects
            .Include(subject => subject.Units)
            .FirstOrDefaultAsync(subject => subject.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Subject>> GetByYearAsync(int year, CancellationToken cancellationToken = default) =>
        await _context.Subjects
            .Include(subject => subject.Units)
            .Where(subject => subject.Year == year)
            .OrderBy(subject => subject.Code)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Subject>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _context.Subjects
            .Include(subject => subject.Units)
            .OrderBy(subject => subject.Code)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
        _context.Subjects.AnyAsync(cancellationToken);

    public Task<int> CountAsync(CancellationToken cancellationToken = default) =>
        _context.Subjects.CountAsync(cancellationToken);

    public Task<int> CountUnitsAsync(CancellationToken cancellationToken = default) =>
        _context.Units.CountAsync(cancellationToken);

    public Task<Unit?> GetUnitAsync(Guid unitId, CancellationToken cancellationToken = default) =>
        _context.Units.FirstOrDefaultAsync(unit => unit.Id == unitId, cancellationToken);

    public async Task AddRangeAsync(IEnumerable<Subject> subjects, CancellationToken cancellationToken = default) =>
        await _context.Subjects.AddRangeAsync(subjects, cancellationToken);

    public async Task AddUnitAsync(Unit unit, CancellationToken cancellationToken = default) =>
        await _context.Units.AddAsync(unit, cancellationToken);

    public Task RemoveUnitAsync(Unit unit, CancellationToken cancellationToken = default)
    {
        _context.Units.Remove(unit);
        return Task.CompletedTask;
    }
}
