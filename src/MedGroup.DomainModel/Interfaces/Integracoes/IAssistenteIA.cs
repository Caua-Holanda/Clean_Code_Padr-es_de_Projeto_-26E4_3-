using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.DomainModel.Interfaces.Integracoes;

public interface IAssistenteIA
{
    Task<RespostaIA> Responder(PedidoIA pedido, CancellationToken cancelamento = default);
}
