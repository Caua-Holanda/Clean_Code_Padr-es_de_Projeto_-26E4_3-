namespace MedGroup.DomainModel.Inteligencia;

public sealed class IndicadoresContatos
{
    public DateTime ReferenciaUtc { get; init; }
    public int Total { get; init; }
    public int Ativos { get; init; }
    public int Inativos { get; init; }
    public double? IdadeMedia { get; init; }
    public Dictionary<string, int> PorFaixaEtaria { get; init; } = new();
    public Dictionary<string, int> PorSexo { get; init; } = new();
}
