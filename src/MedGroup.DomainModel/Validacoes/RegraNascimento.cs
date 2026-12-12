namespace MedGroup.DomainModel.Validacoes;

public abstract class RegraNascimento
{
    private readonly RegraNascimento? _proxima;

    protected RegraNascimento(RegraNascimento? proxima = null)
    {
        _proxima = proxima;
    }

    public void Validar(DateTime nascimento, DateTime hoje)
    {
        Verificar(nascimento.Date, hoje.Date);
        _proxima?.Validar(nascimento, hoje);
    }

    protected abstract void Verificar(DateTime nascimento, DateTime hoje);
}
