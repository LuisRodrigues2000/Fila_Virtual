using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using FilaVirtual.Domain.Exceptions;

namespace FilaVirtual.Web.Middleware;

/// <summary>
/// Middleware global para interceptação e padronização de exceções no pipeline HTTP.
/// </summary>
/// <remarks>
/// <para>
/// Garante que a API nunca vaze stack traces para o cliente e que cada tipo
/// de exceção seja mapeado para o status HTTP correto:
/// </para>
/// <list type="bullet">
/// <item><see cref="DomainException"/> → 400 Bad Request</item>
/// <item><see cref="DbUpdateConcurrencyException"/> → 409 Conflict (D10)</item>
/// <item>Demais exceções → 500 Internal Server Error</item>
/// </list>
/// </remarks>
public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Inicializa o middleware com o delegado do pipeline e o logger.
    /// </summary>
    /// <param name="next">Próximo middleware no pipeline.</param>
    /// <param name="logger">Logger para registro estruturado dos erros.</param>
    public GlobalExceptionHandlingMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Executa o middleware, capturando exceções síncronas e assíncronas do pipeline.
    /// </summary>
    /// <param name="context">Contexto da requisição HTTP.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    /// <summary>
    /// Mapeia a exceção capturada para um status HTTP e resposta JSON padronizada.
    /// </summary>
    /// <param name="context">Contexto HTTP.</param>
    /// <param name="exception">Exceção lançada.</param>
    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        HttpStatusCode statusCode;
        string message = exception.Message;

        switch (exception)
        {
            case DomainException:
                statusCode = HttpStatusCode.BadRequest;
                break;

            case DbUpdateConcurrencyException:
                statusCode = HttpStatusCode.Conflict;
                message = "Conflito de concorrência detectado. O recurso foi alterado por outra operação. Tente novamente.";
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                message = "Ocorreu um erro inesperado. Tente novamente mais tarde.";
                break;
        }

        _logger.LogError(exception, "Erro interceptado pelo middleware: {Message}", exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            StatusCode = context.Response.StatusCode,
            Message = message,
            Type = exception.GetType().Name
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
