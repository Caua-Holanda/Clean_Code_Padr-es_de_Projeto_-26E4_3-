using Microsoft.EntityFrameworkCore;

namespace MedGroup;

public static class BancoConfiguration
{
    public static void AdicionarBanco(this IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.AddDbContext<MedGroupDbContext>(opcoes => Configurar(opcoes, configuracao));
    }

    private static void Configurar(DbContextOptionsBuilder opcoes, IConfiguration configuracao)
    {
        if (configuracao["Database:Provider"] == "SqlServer")
        {
            opcoes.UseSqlServer(configuracao.GetConnectionString("SqlServer"));
            return;
        }
        opcoes.UseSqlite(configuracao.GetConnectionString("DefaultConnection"));
    }

    public static async Task PrepararBanco(this WebApplication aplicacao)
    {
        using var escopo = aplicacao.Services.CreateScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<MedGroupDbContext>();
        if (contexto.Database.IsSqlite()) await contexto.Database.EnsureCreatedAsync();
    }
}
