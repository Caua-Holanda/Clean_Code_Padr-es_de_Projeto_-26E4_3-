using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Auditoria;

public sealed class FiltroAuditoria
{
    public DateOnly? DataInicio { get; set; }
    public DateOnly? DataFim { get; set; }
    public Guid? ContatoId { get; set; }
    public string? Usuario { get; set; }
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 50;

    public void Validar()
    {
        if (DataInicio > DataFim)
            throw new RegraNegocioException("DataInicio deve ser anterior ou igual a DataFim.");
        if (DataFim == DateOnly.MaxValue)
            throw new RegraNegocioException("DataFim deve ser anterior a 9999-12-31.");
        if (Pagina is < 1 or > 1000000 || TamanhoPagina is < 1 or > 200)
            throw new RegraNegocioException("Página: 1 a 1000000; tamanho: 1 a 200.");
    }
}
