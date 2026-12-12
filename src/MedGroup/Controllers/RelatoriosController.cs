using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainService.Inteligencia;
using System.Security.Claims;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/ia")]
public sealed class RelatoriosController : ControllerBase
{
    private readonly AnaliseContatosService _analise;
    private readonly RegistroConsultaService _registro;

    public RelatoriosController(AnaliseContatosService analise, RegistroConsultaService registro)
    {
        _analise = analise;
        _registro = registro;
    }

    [HttpGet("indicadores")]
    public Task<IndicadoresContatos> Indicadores() => _analise.Indicadores();

    [HttpPost("relatorios")]
    public async Task<RegistroAnalise> GerarRelatorio()
    {
        var relatorio = await _analise.GerarRelatorio(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await _registro.Salvar(relatorio);
        return relatorio;
    }
}
