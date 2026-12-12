using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedGroup.DomainModel.Auditoria;

namespace MedGroup.Infra.Mappings;

public sealed class AuditoriaMapping : IEntityTypeConfiguration<RegistroAuditoria>
{
    public void Configure(EntityTypeBuilder<RegistroAuditoria> builder)
    {
        builder.ToTable("Auditoria");
        builder.HasKey(item => item.Id);
        builder.HasIndex(item => new { item.DataHoraUtc, item.Id });
        builder.HasIndex(item => item.ContatoId);
        builder.Property(item => item.Usuario).HasMaxLength(100).IsRequired();
        builder.Property(item => item.Operacao).HasMaxLength(30).IsRequired();
        builder.Property(item => item.DataHoraUtc).HasConversion(
            valor => valor, valor => DateTime.SpecifyKind(valor, DateTimeKind.Utc));
    }
}
