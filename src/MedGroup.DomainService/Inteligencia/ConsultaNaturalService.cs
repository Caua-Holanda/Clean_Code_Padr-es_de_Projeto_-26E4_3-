using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Repositories;

namespace MedGroup.DomainService.Inteligencia;

public sealed class ConsultaNaturalService
{
    private readonly IContatoRepository _contatos;
    private readonly InterpretadorConsulta _interpretador;

    public ConsultaNaturalService(IContatoRepository contatos, InterpretadorConsulta interpretador)
    {
        _contatos = contatos;
        _interpretador = interpretador;
    }

    public async Task<ResultadoConsulta> Consultar(ConsultaNatural consulta)
    {
        consulta.Validar();
        var resposta = await _interpretador.Interpretar(consulta.Pergunta);
        var filtro = InterpretadorConsulta.Ler(resposta.Conteudo);
        var selecao = new FiltroLocalContatos(filtro, DateTime.UtcNow);
        var encontrados = (await _contatos.ReadAll()).Where(selecao.Corresponde)
            .OrderBy(contato => contato.NomeCompleto.ToString()).ThenBy(contato => contato.Id).ToArray();
        return new ResultadoConsulta
        {
            Modelo = resposta.Modelo, FiltroInterpretado = filtro, Total = encontrados.Length,
            Contatos = encontrados.Skip((consulta.Pagina - 1) * consulta.TamanhoPagina)
                .Take(consulta.TamanhoPagina).ToArray()
        };
    }
}
