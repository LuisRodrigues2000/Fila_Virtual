using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FilaVirtual.Application.DTOs.Requests;
using FilaVirtual.Application.DTOs.Responses;
using FilaVirtual.Application.Services;

namespace FilaVirtual.Web.Controllers.Api;

/// <summary>
/// Controller responsável pela gestão da fila virtual via API REST.
/// Expõe operações de ingresso, consulta, chamada e cancelamento de participações na fila.
/// </summary>
/// <remarks>
/// <para>
/// Endpoints administrativos (consulta da fila e chamada do próximo) exigem autenticação
/// conforme decisão D6. Endpoints de acompanhamento do cliente são públicos e utilizam
/// o token secreto como identificador.
/// </para>
/// <para>
/// Requisitos atendidos: RF001, RF002, RF003, RF004, RF005, RF006, RF007
/// </para>
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    /// <summary>
    /// Inicializa uma nova instância do <see cref="TicketsController"/>.
    /// </summary>
    /// <param name="ticketService">Serviço de aplicação para gestão de tickets.</param>
    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    /// <summary>
    /// Cria uma nova participação na fila (ingresso do cliente).
    /// </summary>
    /// <param name="request">Dados do cliente.</param>
    /// <returns>Ticket criado com token de acompanhamento.</returns>
    /// <response code="201">Ingresso realizado com sucesso.</response>
    /// <response code="400">Dados inválidos ou violação de regra de negócio (ex: CPF já na fila).</response>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponse>> Create([FromBody] CreateTicketRequest request)
    {
        var result = await _ticketService.JoinQueueAsync(request);
        return CreatedAtAction(
            nameof(GetByToken),
            new { token = result.Token },
            result);
    }

    /// <summary>
    /// Consulta uma participação pelo token de acompanhamento (uso do cliente).
    /// Não requer autenticação.
    /// </summary>
    /// <param name="token">Token secreto e único gerado no ingresso.</param>
    /// <returns>Dados da participação.</returns>
    /// <response code="200">Ticket encontrado.</response>
    /// <response code="404">Ticket não encontrado.</response>
    [HttpGet("by-token/{token}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponse>> GetByToken(string token)
    {
        var result = await _ticketService.GetTicketByTokenAsync(token);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    /// <summary>
    /// Retorna a fila de clientes aguardando para visualização administrativa.
    /// </summary>
    /// <returns>Lista ordenada da fila.</returns>
    /// <response code="200">Lista retornada com sucesso.</response>
    [HttpGet("queue")]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<TicketResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TicketResponse>>> GetQueue()
    {
        var result = await _ticketService.GetQueueAsync();
        return Ok(result);
    }

    /// <summary>
    /// Consulta a posição na fila e estimativa de tempo de espera pelo token.
    /// </summary>
    /// <param name="token">Token de acompanhamento do cliente.</param>
    /// <returns>Posição e tempo estimado.</returns>
    /// <response code="200">Posição calculada.</response>
    /// <response code="404">Ticket não encontrado.</response>
    [HttpGet("position/{token}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(QueuePositionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QueuePositionResponse>> GetPosition(string token)
    {
        var result = await _ticketService.GetQueuePositionAsync(token);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }

    /// <summary>
    /// Chama o próximo cliente da fila para atendimento (FIFO).
    /// Ao ser chamado, o ticket sai da fila automaticamente (status Completed),
    /// liberando o CPF para um novo ingresso quando necessário.
    /// </summary>
    /// <returns>Ticket chamado.</returns>
    /// <response code="200">Cliente chamado com sucesso.</response>
    /// <response code="400">Fila vazia.</response>
    [HttpPost("call-next")]
    [Authorize]
    [ProducesResponseType(typeof(TicketResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponse>> CallNext()
    {
        var result = await _ticketService.CallNextAsync();
        if (result is null)
        {
            return BadRequest("A fila está vazia.");
        }

        return Ok(result);
    }

    /// <summary>
    /// Cancela uma participação em espera. Pode ser chamado pelo cliente (sem login)
    /// ou pelo funcionário, utilizando o token de acompanhamento.
    /// </summary>
    /// <param name="token">Token da participação.</param>
    /// <returns>Sem conteúdo em caso de sucesso.</returns>
    /// <response code="204">Cancelamento realizado.</response>
    /// <response code="400">Transição de status inválida.</response>
    /// <response code="404">Ticket não encontrado.</response>
    [HttpPost("{token}/cancel")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(string token)
    {
        await _ticketService.CancelTicketAsync(token);
        return NoContent();
    }
}
