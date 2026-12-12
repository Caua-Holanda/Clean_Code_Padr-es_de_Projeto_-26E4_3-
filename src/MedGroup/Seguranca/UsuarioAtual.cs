using System.Security.Claims;
using MedGroup.DomainModel.Interfaces.Auditoria;

namespace MedGroup.Seguranca;

public sealed class UsuarioAtual : IUsuarioAtual
{
    private readonly IHttpContextAccessor _acesso;

    public UsuarioAtual(IHttpContextAccessor acesso) => _acesso = acesso;

    public string Identificador => _acesso.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new InvalidOperationException("Usuário não identificado.");
}
