using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Inteligencia;
using MedGroup.DomainModel.Interfaces.Integracoes;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/ia/historico")]
public sealed class HistoricoAnalisesController : ControllerBase
{
    private readonly IHistoricoAnalises _historico;

    public HistoricoAnalisesController(IHistoricoAnalises historico) => _historico = historico;

    [HttpGet]
    public Task<PaginaAnalises> Listar([FromQuery] FiltroAuditoria filtro) => _historico.Consultar(filtro);

    [HttpPost("consultar")]
    public Task<PaginaAnalises> Consultar(FiltroAuditoria filtro) => _historico.Consultar(filtro);
}
