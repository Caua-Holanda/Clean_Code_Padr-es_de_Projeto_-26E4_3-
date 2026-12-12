using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainService;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/contatos/{id:guid}/exportacao")]
public sealed class ExportacaoController : ControllerBase
{
    private readonly ExportacaoContatoService _exportacao;

    public ExportacaoController(ExportacaoContatoService exportacao) => _exportacao = exportacao;

    [HttpPost]
    public async Task<IActionResult> Exportar(Guid id)
    {
        var exportado = await _exportacao.Exportar(id);
        if (!exportado) return NotFound();

        return NoContent();
    }
}
