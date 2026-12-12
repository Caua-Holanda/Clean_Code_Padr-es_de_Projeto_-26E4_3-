using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Inteligencia;

public sealed class ConsultaNatural
{
    public string Pergunta { get; set; } = string.Empty;
    public int Pagina { get; set; } = 1;
    public int TamanhoPagina { get; set; } = 50;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Pergunta) || Pergunta.Length > 1000)
            throw new RegraNegocioException("Informe uma pergunta com até 1000 caracteres.");
        if (Pagina is < 1 or > 1000000 || TamanhoPagina is < 1 or > 200)
            throw new RegraNegocioException("Página: 1 a 1000000; tamanho: 1 a 200.");
    }
}
