using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.Infra.Mappings;

public sealed class AnaliseMapping : IEntityTypeConfiguration<RegistroAnalise>
{
    public void Configure(EntityTypeBuilder<RegistroAnalise> builder)
    {
        builder.ToTable("Analises");
        builder.HasKey(item => item.Id);
        builder.HasIndex(item => new { item.DataHoraUtc, item.Id });
        builder.Property(item => item.Usuario).HasMaxLength(100).IsRequired();
        builder.Property(item => item.DataHoraUtc).HasConversion(
            valor => valor, valor => DateTime.SpecifyKind(valor, DateTimeKind.Utc));
    }
}
