using System.Text.Json;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Auditoria;
using MedGroup.DomainModel.Interfaces.Integracoes;

namespace MedGroup.DomainService.Inteligencia;

public sealed class RegistroConsultaService
{
    private readonly IHistoricoAnalises _historico;
    private readonly IUsuarioAtual _usuario;

    public RegistroConsultaService(IHistoricoAnalises historico, IUsuarioAtual usuario)
    {
        _historico = historico;
        _usuario = usuario;
    }

    public Task Salvar(RegistroAnalise registro) => _historico.Salvar(registro);

    public async Task<long> Registrar(ConsultaNatural consulta, ResultadoConsulta resultado)
    {
        var registro = new RegistroAnalise
        {
            DataHoraUtc = DateTime.UtcNow, Usuario = _usuario.Identificador,
            Tipo = "ConsultaNatural", Entrada = consulta.Pergunta, Modelo = resultado.Modelo,
            Resultado = JsonSerializer.Serialize(new { resultado.FiltroInterpretado, resultado.Total })
        };
        await _historico.Salvar(registro);
        return registro.Id;
    }
}
