using MedGroup.DomainModel.Entities;
using MedGroup.DomainModel.ValueObjects;

namespace MedGroup.DomainModel.Builders;

public interface IContatoBuilder
{
    IContatoBuilder ComNome(NomeCompleto nome);
    IContatoBuilder ComDadosPessoais(DadosPessoais pessoais);
    Contato Construir();
}
