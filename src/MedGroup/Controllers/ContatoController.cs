using Microsoft.AspNetCore.Mvc;
using MedGroup.DomainModel.Builders;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Services;
using MedGroup.ViewModels;

namespace MedGroup.Controllers;

[ApiController]
[Route("api/contatos")]
public sealed class ContatoController : ControllerBase
{
    private readonly IContatoService _contatos;
    private readonly IContatoBuilder _builder;

    public ContatoController(IContatoService contatos, IContatoBuilder builder)
    {
        _contatos = contatos;
        _builder = builder;
    }

    [HttpGet]
    public Task<IEnumerable<Contato>> Listar() => _contatos.ListarContatos();

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Contato>> Obter(Guid id)
    {
        var contato = await _contatos.ListarContatoId(id);
        if (contato is null) return NotFound();

        return Ok(contato);
    }

    [HttpPost]
    public async Task<ActionResult<Contato>> Adicionar(ContatoViewModel entrada)
    {
        var dados = entrada.ParaDados();
        var contato = _builder.ComNome(dados.Nome)
            .ComDadosPessoais(dados.Pessoais).Construir();
        await _contatos.AdicionarContato(contato);
        return CreatedAtAction(nameof(Obter), new { id = contato.Id }, contato);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Contato>> Atualizar(Guid id, ContatoViewModel entrada)
    {
        var contato = await _contatos.ListarContatoId(id);
        if (contato is null) return NotFound();

        contato.Atualizar(entrada.ParaDados());
        return Ok(await _contatos.AtualizarContato(contato));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<Contato>> AlternarStatus(Guid id)
    {
        var contato = await _contatos.ListarContatoId(id);
        if (contato is null) return NotFound();

        return Ok(await _contatos.AtualizarContatoAtivo(contato));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var removido = await _contatos.DeletarContato(id);
        if (!removido) return NotFound();

        return NoContent();
    }
}
