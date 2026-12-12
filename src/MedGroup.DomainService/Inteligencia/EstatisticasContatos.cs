using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.DomainService.Inteligencia;

public static class EstatisticasContatos
{
    public static int Idade(DateTime nascimento, DateTime hoje)
    {
        var idade = hoje.Year - nascimento.Year;
        return nascimento.Date > hoje.Date.AddYears(-idade) ? idade - 1 : idade;
    }

    public static IndicadoresContatos Calcular(IReadOnlyList<Contato> contatos, DateTime agora)
    {
        var idades = contatos.Select(contato => Idade(contato.DataNascimento, agora)).ToArray();
        return new IndicadoresContatos
        {
            ReferenciaUtc = agora, Total = contatos.Count,
            Ativos = contatos.Count(contato => contato.Ativo),
            Inativos = contatos.Count(contato => !contato.Ativo),
            IdadeMedia = idades.Length == 0 ? null : Math.Round(idades.Average(), 2),
            PorFaixaEtaria = idades.GroupBy(Faixa).ToDictionary(grupo => grupo.Key, grupo => grupo.Count()),
            PorSexo = contatos.GroupBy(contato => contato.Sexo.ToString())
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Count())
        };
    }

    private static string Faixa(int idade) => idade switch
    {
        < 30 => "18-29",
        < 60 => "30-59",
        _ => "60+"
    };
}
