using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainService.Inteligencia;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/ia/consultas")]
public sealed class InteligenciaController : ControllerBase
{
    private readonly ConsultaNaturalService _consulta;
    private readonly RegistroConsultaService _registro;

    public InteligenciaController(ConsultaNaturalService consulta, RegistroConsultaService registro)
    {
        _consulta = consulta;
        _registro = registro;
    }

    [HttpPost]
    public async Task<ResultadoConsulta> Consultar(ConsultaNatural entrada)
    {
        var resultado = await _consulta.Consultar(entrada);
        var id = await _registro.Registrar(entrada, resultado);
        return new ResultadoConsulta
        {
            AnaliseId = id, Modelo = resultado.Modelo, FiltroInterpretado = resultado.FiltroInterpretado,
            Total = resultado.Total, Contatos = resultado.Contatos
        };
    }
}
