namespace MedGroup.DomainModel.Inteligencia;

public sealed record PaginaAnalises(int Total, IReadOnlyList<RegistroAnalise> Registros);
