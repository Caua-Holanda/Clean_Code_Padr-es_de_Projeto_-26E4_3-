using MedGroup.DomainModel.Exceptions;

namespace MedGroup.DomainModel.Validacoes;

public sealed class IdadeSuperiorAUmAno : RegraNascimento
{
    public IdadeSuperiorAUmAno(RegraNascimento? proxima = null) : base(proxima) { }

    protected override void Verificar(DateTime nascimento, DateTime hoje)
    {
        if (nascimento > hoje.AddYears(-1))
            throw new RegraNegocioException("O contato deve ter pelo menos 1 ano.");
    }
}
