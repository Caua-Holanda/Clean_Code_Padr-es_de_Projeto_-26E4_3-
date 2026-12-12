using MedGroup.DomainModel.Entities;

namespace MedGroup.DomainModel.Inteligencia;

public sealed class ResultadoConsulta
{
    public long AnaliseId { get; init; }
    public string Modelo { get; init; } = string.Empty;
    public FiltroContatoIA FiltroInterpretado { get; init; } = new();
    public int Total { get; init; }
    public IReadOnlyList<Contato> Contatos { get; init; } = Array.Empty<Contato>();
    public string Aviso => "Confira o filtro interpretado; a IA pode interpretar incorretamente o texto. "
        + (FiltroInterpretado.Ativo switch
        {
            true => "A busca inclui apenas ativos. Reative o contato ou peça ativos e inativos para incluí-lo.",
            false => "A busca inclui apenas inativos.",
            null => "A busca inclui ativos e inativos que atendam aos demais filtros."
        });
}
