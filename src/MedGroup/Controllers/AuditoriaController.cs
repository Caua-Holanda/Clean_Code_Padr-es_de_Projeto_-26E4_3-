using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainModel.Auditoria;
using MedGroup.DomainModel.Interfaces.Auditoria;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/auditoria")]
public sealed class AuditoriaController : ControllerBase
{
    private readonly IConsultaAuditoria _consulta;

    public AuditoriaController(IConsultaAuditoria consulta) => _consulta = consulta;

    [HttpGet]
    public Task<PaginaAuditoria> Listar([FromQuery] FiltroAuditoria filtro) => _consulta.Consultar(filtro);

    [HttpPost("consultar")]
    public Task<PaginaAuditoria> Consultar([FromBody] FiltroAuditoria filtro) => _consulta.Consultar(filtro);
}
