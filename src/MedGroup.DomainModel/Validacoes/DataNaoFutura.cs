using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Validacoes;

public sealed class DataNaoFutura : RegraNascimento
{
    public DataNaoFutura(RegraNascimento? proxima = null) : base(proxima) { }

    protected override void Verificar(DateTime nascimento, DateTime hoje)
    {
        if (nascimento > hoje)
            throw new RegraNegocioException("A data de nascimento não pode ser futura.");
    }
}
