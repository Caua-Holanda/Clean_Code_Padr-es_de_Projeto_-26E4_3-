using System.Text.Json;
using MedGroup.DomainModel.Entities;

namespace MedGroup.Infra.Auditoria;

public static class CapturaContato
{
    public static string? Serializar(Contato? contato)
    {
        if (contato is null) return null;

        return JsonSerializer.Serialize(new
        {
            contato.Id,
            contato.NomeCompleto.PrimeiroNome,
            contato.NomeCompleto.Sobrenome,
            contato.DataNascimento,
            contato.Sexo,
            contato.Ativo
        });
    }

    public static string Operacao(Contato? anterior, Contato? posterior)
    {
        if (anterior is null) return "Cadastro";
        if (posterior is null) return "Exclusao";
        if (anterior.Ativo == posterior.Ativo) return "Alteracao";

        return posterior.Ativo ? "Ativacao" : "Desativacao";
    }
}
