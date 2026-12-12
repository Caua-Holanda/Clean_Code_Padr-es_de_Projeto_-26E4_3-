namespace MedGroup.DomainModel.Inteligencia;

public sealed class IAIndisponivelException : Exception
{
    public int StatusHttp { get; }

    public IAIndisponivelException(string mensagem, int statusHttp = 503) : base(mensagem)
    {
        StatusHttp = statusHttp;
    }
}
