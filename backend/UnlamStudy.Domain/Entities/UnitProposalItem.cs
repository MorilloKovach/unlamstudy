using UnlamStudy.Domain.Exceptions;

namespace UnlamStudy.Domain.Entities;

/// <summary>
/// Unidad incluida dentro de una propuesta de estructura de una materia.
/// Si <see cref="ExistingUnitId"/> tiene valor, la propuesta renombra o reordena
/// una unidad existente; si es null, propone una unidad nueva.
/// </summary>
public class UnitProposalItem
{
    public const int MaxTitleLength = 200;

    public Guid Id { get; private set; }

    public Guid UnitProposalId { get; private set; }

    /// <summary>Unidad existente que se renombra o reordena, o null si es nueva.</summary>
    public Guid? ExistingUnitId { get; private set; }

    public int UnitNumber { get; private set; }

    public string Title { get; private set; } = string.Empty;

    // Navegación.
    public UnitProposal? Proposal { get; private set; }

    // Constructor requerido por EF Core.
    private UnitProposalItem()
    {
    }

    public UnitProposalItem(Guid id, Guid? existingUnitId, int unitNumber, string title)
    {
        if (id == Guid.Empty)
        {
            throw new DomainException("El Id del ítem de la propuesta no puede ser un Guid vacío.");
        }

        if (existingUnitId == Guid.Empty)
        {
            throw new DomainException("La unidad existente indicada en la propuesta no es válida.");
        }

        if (unitNumber <= 0)
        {
            throw new DomainException("El número de unidad debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("El título de la unidad es obligatorio.");
        }

        var trimmedTitle = title.Trim();

        if (trimmedTitle.Length > MaxTitleLength)
        {
            throw new DomainException(
                $"El título de la unidad no puede superar los {MaxTitleLength} caracteres.");
        }

        Id = id;
        ExistingUnitId = existingUnitId;
        UnitNumber = unitNumber;
        Title = trimmedTitle;
    }

    internal void AttachTo(UnitProposal proposal)
    {
        Proposal = proposal ?? throw new DomainException("La propuesta no puede ser nula.");
        UnitProposalId = proposal.Id;
    }
}
