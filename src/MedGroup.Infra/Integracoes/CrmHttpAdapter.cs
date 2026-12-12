using System.Net.Http.Json;
using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Interfaces.Integracoes;

namespace MedGroup.Infra.Integracoes;

public sealed class CrmHttpAdapter : IExportadorContato
{
    private readonly HttpClient _cliente;

    public CrmHttpAdapter(HttpClient cliente) => _cliente = cliente;

    public async Task Exportar(Contato contato)
    {
        if (_cliente.BaseAddress is null)
            throw new InvalidOperationException("Configure Crm:BaseUrl para exportar contatos.");

        using var resposta = await _cliente.PostAsJsonAsync("contacts", Converter(contato));
        resposta.EnsureSuccessStatusCode();
    }

    private static object Converter(Contato contato) => new
    {
        externalId = contato.Id,
        fullName = contato.NomeCompleto.ToString(),
        birthDate = contato.DataNascimento.ToString("yyyy-MM-dd"),
        active = contato.Ativo
    };
}
