namespace MedGroup.DomainModel.Inteligencia;

public sealed class RegistroAnalise
{
    public long Id { get; set; }
    public DateTime DataHoraUtc { get; init; }
    public string Usuario { get; init; } = string.Empty;
    public string Tipo { get; init; } = string.Empty;
    public string Modelo { get; init; } = string.Empty;
    public string Entrada { get; init; } = string.Empty;
    public string Resultado { get; init; } = string.Empty;
    public string? IndicadoresJson { get; init; }
}
