using UnlamStudy.Application.Abstractions.Persistence;
using UnlamStudy.Application.Abstractions.Security;
using UnlamStudy.Application.Abstractions.Services;
using UnlamStudy.Application.Dtos.Me;
using UnlamStudy.Domain.Entities;
using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Application.Services;

/// <inheritdoc cref="IProfileService" />
public class ProfileService : IProfileService
{
    private const int MinimumPasswordLength = 10;
    private const int MaximumPasswordBytes = 72;

    private readonly IUserRepository _userRepository;
    private readonly IUserSubjectRepository _userSubjectRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IExamRepository _examRepository;
    private readonly IStudyGuideRepository _guideRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public ProfileService(
        IUserRepository userRepository,
        IUserSubjectRepository userSubjectRepository,
        IResourceRepository resourceRepository,
        IExamRepository examRepository,
        IStudyGuideRepository guideRepository,
        ISubjectRepository subjectRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _userSubjectRepository = userSubjectRepository ?? throw new ArgumentNullException(nameof(userSubjectRepository));
        _resourceRepository = resourceRepository ?? throw new ArgumentNullException(nameof(resourceRepository));
        _examRepository = examRepository ?? throw new ArgumentNullException(nameof(examRepository));
        _guideRepository = guideRepository ?? throw new ArgumentNullException(nameof(guideRepository));
        _subjectRepository = subjectRepository ?? throw new ArgumentNullException(nameof(subjectRepository));
        _passwordHasher = passwordHasher ?? throw new ArgumentNullException(nameof(passwordHasher));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(userId, cancellationToken);
        var submissions = await GetMySubmissionsAsync(userId, cancellationToken);
        var approvedSubjects = await GetApprovedSubjectsAsync(userId, cancellationToken);

        return MapProfile(user, submissions, approvedSubjects);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var user = await GetUserOrThrowAsync(userId, cancellationToken);
        user.Rename(request.FullName);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var submissions = await GetMySubmissionsAsync(userId, cancellationToken);
        var approvedSubjects = await GetApprovedSubjectsAsync(userId, cancellationToken);
        return MapProfile(user, submissions, approvedSubjects);
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < MinimumPasswordLength)
        {
            throw new DomainException($"La nueva contraseña debe tener al menos {MinimumPasswordLength} caracteres.");
        }

        if (System.Text.Encoding.UTF8.GetByteCount(request.NewPassword) > MaximumPasswordBytes)
        {
            throw new DomainException("La nueva contraseña es demasiado larga. Usá como máximo 72 bytes.");
        }

        var user = await GetUserOrThrowAsync(userId, cancellationToken);

        if (!_passwordHasher.Verify(request.CurrentPassword ?? string.Empty, user.PasswordHash))
        {
            throw new DomainException("La contraseña actual no es correcta.");
        }

        if (_passwordHasher.Verify(request.NewPassword, user.PasswordHash))
        {
            throw new DomainException("La nueva contraseña debe ser distinta de la actual.");
        }

        user.ChangePasswordHash(_passwordHasher.Hash(request.NewPassword));
        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<MySubmissionsDto> GetMySubmissionsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var subjects = await _subjectRepository.GetAllAsync(cancellationToken);
        var subjectById = subjects.ToDictionary(subject => subject.Id);
        var subjectByUnitId = subjects
            .SelectMany(subject => subject.Units.Select(unit => new { unit.Id, Subject = subject }))
            .ToDictionary(item => item.Id, item => item.Subject);

        var resources = await _resourceRepository.GetByUploaderAsync(userId, cancellationToken);
        var exams = await _examRepository.GetByUploaderAsync(userId, cancellationToken);
        var guides = await _guideRepository.GetByUploaderAsync(userId, cancellationToken);

        var items = new List<MySubmissionDto>();

        foreach (var resource in resources)
        {
            var subject = subjectByUnitId.GetValueOrDefault(resource.UnitId);
            items.Add(new MySubmissionDto(
                resource.Id,
                "Resource",
                subject?.Id ?? Guid.Empty,
                subject?.Name ?? "Sin materia",
                resource.Title,
                resource.Status.ToString(),
                resource.CreatedAt,
                resource.ReviewedAt,
                resource.ReviewNote));
        }

        foreach (var exam in exams)
        {
            var subject = subjectById.GetValueOrDefault(exam.SubjectId);
            items.Add(new MySubmissionDto(
                exam.Id,
                "Exam",
                exam.SubjectId,
                subject?.Name ?? "Sin materia",
                exam.Title,
                exam.Status.ToString(),
                exam.CreatedAt,
                exam.ReviewedAt,
                exam.ReviewNote));
        }

        foreach (var guide in guides)
        {
            var subject = subjectById.GetValueOrDefault(guide.SubjectId);
            items.Add(new MySubmissionDto(
                guide.Id,
                "Guide",
                guide.SubjectId,
                subject?.Name ?? "Sin materia",
                guide.Title,
                guide.Status.ToString(),
                guide.CreatedAt,
                guide.ReviewedAt,
                guide.ReviewNote));
        }

        var ordered = items
            .OrderByDescending(item => item.CreatedAt)
            .ToList();

        return new MySubmissionsDto(
            ordered.Count(item => item.Status == "Approved"),
            ordered.Count(item => item.Status == "Pending"),
            ordered.Count(item => item.Status == "Rejected"),
            ordered);
    }

    private async Task<User> GetUserOrThrowAsync(Guid userId, CancellationToken cancellationToken) =>
        await _userRepository.GetByIdAsync(userId, cancellationToken)
        ?? throw new KeyNotFoundException("No se encontró el usuario autenticado.");

    private async Task<IReadOnlyList<ApprovedSubjectDto>> GetApprovedSubjectsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var approved = (await _userSubjectRepository.GetByUserAsync(userId, cancellationToken))
            .Where(userSubject => userSubject.IsApproved)
            .ToList();

        if (approved.Count == 0)
        {
            return Array.Empty<ApprovedSubjectDto>();
        }

        var subjects = await _subjectRepository.GetAllAsync(cancellationToken);
        var subjectById = subjects.ToDictionary(subject => subject.Id);

        return approved
            .Where(userSubject => subjectById.ContainsKey(userSubject.SubjectId))
            .Select(userSubject =>
            {
                var subject = subjectById[userSubject.SubjectId];
                return new ApprovedSubjectDto(
                    subject.Id,
                    subject.Name,
                    subject.Code,
                    subject.Year,
                    userSubject.Grade,
                    userSubject.ApprovedAt!.Value);
            })
            .OrderByDescending(subject => subject.ApprovedAt)
            .ThenBy(subject => subject.Name)
            .ToList();
    }

    private static UserProfileDto MapProfile(
        User user,
        MySubmissionsDto submissions,
        IReadOnlyList<ApprovedSubjectDto> approvedSubjects)
    {
        var grades = approvedSubjects
            .Where(subject => subject.Grade.HasValue)
            .Select(subject => subject.Grade!.Value)
            .ToList();

        return new UserProfileDto(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            user.ReputationPoints,
            user.CreatedAt,
            submissions.Approved,
            submissions.Pending,
            submissions.Rejected,
            approvedSubjects.Count,
            grades.Count == 0 ? null : Math.Round(grades.Average(), 2),
            approvedSubjects);
    }
}
