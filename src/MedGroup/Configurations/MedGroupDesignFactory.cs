using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MedGroup;

public sealed class MedGroupDesignFactory : IDesignTimeDbContextFactory<MedGroupDbContext>
{
    public MedGroupDbContext CreateDbContext(string[] args)
    {
        var configuracao = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables().Build();
        var conexao = configuracao.GetConnectionString("SqlServer")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=MedGroup;Trusted_Connection=True";
        var opcoes = new DbContextOptionsBuilder<MedGroupDbContext>().UseSqlServer(conexao).Options;
        return new MedGroupDbContext(opcoes);
    }
}
