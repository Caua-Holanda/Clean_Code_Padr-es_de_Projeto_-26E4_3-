namespace MedGroup.DomainModel.Exceptions;

public sealed class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
