using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UnlamStudy.Domain.Entities;

namespace UnlamStudy.Infrastructure.Persistence.Configurations;

public class UnitProposalItemConfiguration : IEntityTypeConfiguration<UnitProposalItem>
{
    public void Configure(EntityTypeBuilder<UnitProposalItem> builder)
    {
        builder.ToTable("UnitProposalItems");

        builder.HasKey(item => item.Id);

        builder.Property(item => item.Title)
            .IsRequired()
            .HasMaxLength(UnitProposalItem.MaxTitleLength);

        builder.Property(item => item.UnitNumber)
            .IsRequired();

        // La unicidad de (propuesta, número) la garantiza el dominio. El índice es
        // solo de consulta: al reemplazar los ítems de una propuesta, EF puede
        // insertar antes de borrar y un índice único rompería la edición.
        builder.HasIndex(item => new { item.UnitProposalId, item.UnitNumber });

        builder.HasIndex(item => item.ExistingUnitId);

        // Si una unidad se elimina, la propuesta pendiente no debe arrastrarla:
        // el ítem pierde la referencia y pasa a tratarse como una unidad nueva.
        builder.HasOne<Unit>()
            .WithMany()
            .HasForeignKey(item => item.ExistingUnitId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
