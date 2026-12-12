using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.Exceptions;
using MedGroup.DomainModel.ValueObjects;

namespace MedGroup.DomainModel.Builders;

public sealed class ContatoBuilder : IContatoBuilder
{
    private NomeCompleto? _nome;
    private DadosPessoais? _pessoais;

    public IContatoBuilder ComNome(NomeCompleto nome)
    {
        _nome = nome;
        return this;
    }

    public IContatoBuilder ComDadosPessoais(DadosPessoais pessoais)
    {
        _pessoais = pessoais;
        return this;
    }

    public Contato Construir()
    {
        var nome = _nome ?? throw new RegraNegocioException("Informe o nome.");
        var pessoais = _pessoais ?? throw new RegraNegocioException("Informe os dados pessoais.");
        return Contato.Criar(new DadosContato(nome, pessoais));
    }
}
