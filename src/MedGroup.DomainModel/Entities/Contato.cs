using MedGroup.DomainModel.Exceptions;
using MedGroup.DomainModel.Validacoes;
using MedGroup.DomainModel.ValueObjects;

namespace MedGroup.DomainModel.Entities;

public sealed class Contato : EntityBase
{
    private Contato() { }

    public NomeCompleto NomeCompleto { get; private set; } = null!;
    public DateTime DataNascimento { get; private set; }
    public bool Ativo { get; private set; }
    public char Sexo { get; private set; }

    public static Contato Criar(DadosContato dados)
    {
        Validar(dados);
        var contato = new Contato { Ativo = true };
        contato.Aplicar(dados);
        return contato;
    }

    public void Atualizar(DadosContato dados)
    {
        if (!Ativo)
            throw new RegraNegocioException("Não é possível atualizar um contato inativo.");

        Validar(dados);
        Aplicar(dados);
    }

    public void AlternarStatusAtivo() => Ativo = !Ativo;

    private static void Validar(DadosContato dados)
    {
        ArgumentNullException.ThrowIfNull(dados);
        ArgumentNullException.ThrowIfNull(dados.Nome);
        ArgumentNullException.ThrowIfNull(dados.Pessoais);
        RegrasNascimento.Criar().Validar(dados.Pessoais.DataNascimento, DateTime.Today);
    }

    private void Aplicar(DadosContato dados)
    {
        NomeCompleto = dados.Nome;
        DataNascimento = dados.Pessoais.DataNascimento.Date;
        Sexo = dados.Pessoais.Sexo;
    }
}
