using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.ValueObjects;

namespace MedGroup.Infra.Mappings;

public sealed class ContatoMapping : IEntityTypeConfiguration<Contato>
{
    public void Configure(EntityTypeBuilder<Contato> builder)
    {
        builder.ToTable("Contato");
        builder.HasKey(contato => contato.Id);
        builder.OwnsOne(contato => contato.NomeCompleto, ConfigurarNome);
        builder.Property(contato => contato.DataNascimento).IsRequired().HasColumnType("Datetime");
        builder.Property(contato => contato.Sexo).IsRequired().HasColumnType("char(1)");
        builder.Property(contato => contato.Ativo).IsRequired().HasColumnType("bit");
    }

    private static void ConfigurarNome(OwnedNavigationBuilder<Contato, NomeCompleto> nome)
    {
        nome.Property(parte => parte.PrimeiroNome)
            .HasColumnName("PrimeiroNome").IsRequired().HasColumnType("varchar(100)");
        nome.Property(parte => parte.Sobrenome)
            .HasColumnName("Sobrenome").IsRequired().HasColumnType("varchar(50)");
    }
}
