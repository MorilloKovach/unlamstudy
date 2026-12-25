using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Subjects;
using UnlamStudy.Application.Seed;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Application.Services;

/// <inheritdoc cref="ISubjectService" />
public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;
    private readonly ISubjectPrerequisiteRepository _prerequisiteRepository;
    private readonly IUserSubjectRepository _userSubjectRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubjectService(
        ISubjectRepository subjectRepository,
        ISubjectPrerequisiteRepository prerequisiteRepository,
        IUserSubjectRepository userSubjectRepository,
        IUnitOfWork unitOfWork)
    {
        _subjectRepository = subjectRepository ?? throw new ArgumentNullException(nameof(subjectRepository));
        _prerequisiteRepository = prerequisiteRepository ?? throw new ArgumentNullException(nameof(prerequisiteRepository));
        _userSubjectRepository = userSubjectRepository ?? throw new ArgumentNullException(nameof(userSubjectRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<IReadOnlyList<SubjectDto>> GetSubjectsByYearAsync(
        int year,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        if (year <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(year), "El año debe ser mayor a cero.");
        }

        var subjects = await _subjectRepository.GetByYearAsync(year, cancellationToken);
        var userSubjects = await GetUserSubjectMapAsync(userId, cancellationToken);

        return subjects
            .Select(subject => MapToDto(subject, userSubjects.GetValueOrDefault(subject.Id)))
            .ToList();
    }

    public async Task<IReadOnlyList<SubjectDto>> GetAllSubjectsAsync(
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var subjects = await _subjectRepository.GetAllAsync(cancellationToken);
        var userSubjects = await GetUserSubjectMapAsync(userId, cancellationToken);

        return subjects
            .Select(subject => MapToDto(subject, userSubjects.GetValueOrDefault(subject.Id)))
            .ToList();
    }

    public async Task<IReadOnlyList<UnitDto>> GetUnitsBySubjectAsync(Guid subjectId, CancellationToken cancellationToken = default)
    {
        var subject = await _subjectRepository.GetByIdAsync(subjectId, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la materia con Id '{subjectId}'.");

        return subject.Units
            .OrderBy(unit => unit.UnitNumber)
            .Select(unit => new UnitDto(unit.Id, unit.SubjectId, unit.UnitNumber, unit.Title))
            .ToList();
    }

    public async Task AddMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default)
    {
        var subject = await _subjectRepository.GetByIdAsync(subjectId, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la materia con Id '{subjectId}'.");

        var existing = await _userSubjectRepository.GetAsync(userId, subjectId, cancellationToken);
        if (existing is not null)
        {
            if (existing.IsApproved)
            {
                throw new DomainException(
                    "La materia ya está marcada como aprobada. Quitá la aprobación si querés cursarla.");
            }

            return;
        }

        await _userSubjectRepository.AddAsync(
            new UserSubject(Guid.NewGuid(), userId, subject.Id),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveMySubjectAsync(Guid userId, Guid subjectId, CancellationToken cancellationToken = default)
    {
        var existing = await _userSubjectRepository.GetAsync(userId, subjectId, cancellationToken);
        if (existing is null)
        {
            return;
        }

        if (existing.IsApproved)
        {
            throw new DomainException(
                "No podés quitar una materia aprobada. Quitá primero su aprobación.");
        }

        await _userSubjectRepository.RemoveAsync(existing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkMySubjectApprovedAsync(
        Guid userId,
        Guid subjectId,
        int? grade,
        CancellationToken cancellationToken = default)
    {
        var subject = await _subjectRepository.GetByIdAsync(subjectId, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la materia con Id '{subjectId}'.");

        var existing = await _userSubjectRepository.GetAsync(userId, subjectId, cancellationToken);
        if (existing is null)
        {
            existing = new UserSubject(Guid.NewGuid(), userId, subject.Id);
            existing.MarkApproved(grade);
            await _userSubjectRepository.AddAsync(existing, cancellationToken);
        }
        else if (existing.IsApproved)
        {
            existing.SetGrade(grade);
        }
        else
        {
            existing.MarkApproved(grade);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearMySubjectApprovalAsync(
        Guid userId,
        Guid subjectId,
        CancellationToken cancellationToken = default)
    {
        var existing = await _userSubjectRepository.GetAsync(userId, subjectId, cancellationToken);
        if (existing is null || !existing.IsApproved)
        {
            return;
        }

        // Se elimina la fila para que la materia quede libre: no vuelve a "Mis materias".
        await _userSubjectRepository.RemoveAsync(existing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SubjectDto>> SeedFirstYearSubjectsAsync(CancellationToken cancellationToken = default)
    {
        if (await _subjectRepository.AnyAsync(cancellationToken))
        {
            var existing = await _subjectRepository.GetAllAsync(cancellationToken);
            return existing.Select(subject => MapToDto(subject)).ToList();
        }

        var subjects = FirstYearSubjects.Create();

        await _subjectRepository.AddRangeAsync(subjects, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subjects.Select(subject => MapToDto(subject)).ToList();
    }

    public async Task<IReadOnlyList<SubjectDto>> SeedAllSubjectsAsync(CancellationToken cancellationToken = default)
    {
        var existing = await _subjectRepository.GetAllAsync(cancellationToken);
        var existingCodes = existing
            .Select(subject => subject.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var missing = new List<Subject>();

        foreach (var subject in CurriculumSubjects.Create())
        {
            if (existingCodes.Add(subject.Code))
            {
                missing.Add(subject);
            }
        }

        if (missing.Count == 0)
        {
            return existing.Select(subject => MapToDto(subject)).ToList();
        }

        await _subjectRepository.AddRangeAsync(missing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return existing
            .Concat(missing)
            .OrderBy(subject => subject.Code, StringComparer.Ordinal)
            .Select(subject => MapToDto(subject))
            .ToList();
    }

    public async Task<int> SyncPrerequisitesAsync(CancellationToken cancellationToken = default)
    {
        var subjects = await _subjectRepository.GetAllAsync(cancellationToken);
        var subjectByCode = subjects.ToDictionary(subject => subject.Code, StringComparer.OrdinalIgnoreCase);
        var existingLinks = await _prerequisiteRepository.GetAllAsync(cancellationToken);

        var desiredPairs = new HashSet<(Guid SubjectId, Guid PrerequisiteSubjectId)>();

        foreach (var (subjectCode, prerequisiteCodes) in CurriculumPrerequisites.RequiredBySubjectCode)
        {
            if (!subjectByCode.TryGetValue(subjectCode, out var subject))
            {
                continue;
            }

            foreach (var prerequisiteCode in prerequisiteCodes)
            {
                if (!subjectByCode.TryGetValue(prerequisiteCode, out var prerequisite))
                {
                    continue;
                }

                if (subject.Id == prerequisite.Id)
                {
                    continue;
                }

                desiredPairs.Add((subject.Id, prerequisite.Id));
            }
        }

        var existingPairs = existingLinks
            .Select(link => (link.SubjectId, link.PrerequisiteSubjectId))
            .ToHashSet();

        var toAdd = desiredPairs
            .Where(pair => !existingPairs.Contains(pair))
            .Select(pair => new SubjectPrerequisite(Guid.NewGuid(), pair.SubjectId, pair.PrerequisiteSubjectId))
            .ToList();

        var toRemove = existingLinks
            .Where(link => !desiredPairs.Contains((link.SubjectId, link.PrerequisiteSubjectId)))
            .ToList();

        if (toAdd.Count > 0)
        {
            await _prerequisiteRepository.AddRangeAsync(toAdd, cancellationToken);
        }

        if (toRemove.Count > 0)
        {
            _prerequisiteRepository.RemoveRange(toRemove);
        }

        if (toAdd.Count > 0 || toRemove.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return desiredPairs.Count;
    }

    private async Task<Dictionary<Guid, UserSubject>> GetUserSubjectMapAsync(
        Guid? userId,
        CancellationToken cancellationToken) =>
        userId is null
            ? new Dictionary<Guid, UserSubject>()
            : (await _userSubjectRepository.GetByUserAsync(userId.Value, cancellationToken))
                .ToDictionary(userSubject => userSubject.SubjectId);

    internal static SubjectDto MapToDto(Subject subject, UserSubject? userSubject = null) => new(
        subject.Id,
        subject.Name,
        subject.Code,
        subject.Year,
        subject.Units
            .OrderBy(u => u.UnitNumber)
            .Select(u => new UnitDto(u.Id, u.SubjectId, u.UnitNumber, u.Title))
            .ToList(),
        userSubject is not null && !userSubject.IsApproved,
        userSubject?.IsApproved ?? false,
        userSubject?.Grade);
}
