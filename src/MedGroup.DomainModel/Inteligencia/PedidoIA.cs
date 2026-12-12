namespace MedGroup.DomainModel.Inteligencia;

public sealed class PedidoIA
{
    public string Instrucao { get; init; } = string.Empty;
    public string Conteudo { get; init; } = string.Empty;
    public bool Json { get; init; }
}
