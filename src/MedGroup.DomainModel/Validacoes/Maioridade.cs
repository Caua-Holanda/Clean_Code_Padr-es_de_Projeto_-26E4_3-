using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Validacoes;

public sealed class Maioridade : RegraNascimento
{
    public Maioridade(RegraNascimento? proxima = null) : base(proxima) { }

    protected override void Verificar(DateTime nascimento, DateTime hoje)
    {
        if (nascimento > hoje.AddYears(-18))
            throw new RegraNegocioException("O contato deve ter no mínimo 18 anos.");
    }
}
