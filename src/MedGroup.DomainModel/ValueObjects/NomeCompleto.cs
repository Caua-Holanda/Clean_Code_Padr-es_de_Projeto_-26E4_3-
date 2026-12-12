using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.ValueObjects;

public sealed record NomeCompleto
{
    public string PrimeiroNome { get; private set; }
    public string Sobrenome { get; private set; }

    public NomeCompleto(string primeiroNome, string sobrenome)
    {
        PrimeiroNome = ValidarParte(primeiroNome);
        Sobrenome = ValidarParte(sobrenome);
    }

    private static string ValidarParte(string valor)
    {
        var parte = valor?.Trim() ?? string.Empty;
        if (parte.Length is < 2 or > 50)
            throw new RegraNegocioException("Cada parte do nome deve ter de 2 a 50 caracteres.");

        return parte;
    }

    public override string ToString() => $"{PrimeiroNome} {Sobrenome}";
}
