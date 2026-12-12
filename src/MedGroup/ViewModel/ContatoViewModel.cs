using MedGroup.DomainModel.ValueObjects;

namespace MedGroup.ViewModels;

public sealed class ContatoViewModel
{
    public string PrimeiroNome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public char Sexo { get; set; }

    public DadosContato ParaDados() => new(
        new NomeCompleto(PrimeiroNome, Sobrenome),
        new DadosPessoais(DataNascimento, Sexo));
}
