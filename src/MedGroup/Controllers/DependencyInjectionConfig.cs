using MedGroup.DomainModel.Interfaces.UoW;
using MedGroup.Infra.UoW;
using MedGroup.DomainModel.Builders;
using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainModel.Interfaces.Repositories;
using MedGroup.DomainModel.Interfaces.Services;
using MedGroup.DomainService;
using MedGroup.Infra.Integracoes;
using MedGroup.Infra.Repository;

namespace MedGroup;

public static class DependencyInjectionConfig
{
    public static void AdicionarAplicacao(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, EntityFrameworkUnitOfWork>();
        services.AddScoped<IContatoRepository, ContatoRepository>();
        services.AddScoped<IContatoService, ContatoService>();
        services.AddTransient<IContatoBuilder, ContatoBuilder>();
        services.AddScoped<ExportacaoContatoService>();
    }

    public static void AdicionarCrm(this IServiceCollection services, IConfiguration configuracao)
    {
        services.AddHttpClient<IExportadorContato, CrmHttpAdapter>(cliente =>
        {
            var endereco = configuracao["Crm:BaseUrl"];
            if (string.IsNullOrWhiteSpace(endereco)) return;

            cliente.BaseAddress = new Uri(endereco.TrimEnd('/') + "/");
            cliente.Timeout = TimeSpan.FromSeconds(10);
        });
    }
}
