using MedGroup.DomainModel.Exceptions;
using MedGroup.DomainModel.Inteligencia;

namespace MedGroup.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _next(contexto);
        }
        catch (RegraNegocioException erro)
        {
            contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
            await contexto.Response.WriteAsJsonAsync(new { mensagem = erro.Message });
        }
        catch (IAIndisponivelException erro)
        {
            contexto.Response.StatusCode = erro.StatusHttp;
            await contexto.Response.WriteAsJsonAsync(new { mensagem = erro.Message });
        }
        catch (Exception erro)
        {
            _logger.LogError(erro, "Falha ao processar requisição.");
            await ResponderErroInterno(contexto);
        }
    }

    private static Task ResponderErroInterno(HttpContext contexto)
    {
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return contexto.Response.WriteAsJsonAsync(new { mensagem = "Erro interno no servidor." });
    }
}
