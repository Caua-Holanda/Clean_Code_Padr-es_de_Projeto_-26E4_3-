using MedGroup.DomainModel.Interfaces.Auditoria;
using MedGroup.DomainModel.Interfaces.Integracoes;
using MedGroup.DomainService.Inteligencia;
using MedGroup.Infra.Auditoria;
using MedGroup.Infra.Inteligencia;
using MedGroup.Seguranca;

namespace MedGroup;

public static class AnaliseConfiguration
{
    public static void AdicionarAnalise(this IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IUsuarioAtual, UsuarioAtual>();
        servicos.AddScoped<IConsultaAuditoria, ConsultaAuditoria>();
        servicos.AddScoped<IHistoricoAnalises, HistoricoAnalises>();
        servicos.AddScoped<AnaliseContatosService>();
        servicos.AddScoped<InterpretadorConsulta>();
        servicos.AddScoped<ConsultaNaturalService>();
        servicos.AddScoped<RegistroConsultaService>();
        servicos.AddSingleton(configuracao.GetSection("OpenRouter").Get<OpenRouterOptions>() ?? new());
        servicos.AddHttpClient<IAssistenteIA, OpenRouterAdapter>(cliente =>
            cliente.Timeout = TimeSpan.FromSeconds(90));
    }
}
