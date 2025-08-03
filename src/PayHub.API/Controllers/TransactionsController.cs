using Microsoft.AspNetCore.Mvc;
using PayHub.Application.DTOs;
using PayHub.Application.Services;
using Microsoft.AspNetCore.Authorization;

namespace PayHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;
    private readonly ILogger<TransactionsController> _logger;

    public TransactionsController(ITransactionService transactionService, ILogger<TransactionsController> logger)
    {
        _transactionService = transactionService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las transacciones
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAll()
    {
        try
        {
            var transactions = await _transactionService.GetAllAsync();
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todas las transacciones");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Obtiene una transacción por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TransactionDto>> GetById(int id)
    {
        try
        {
            var transaction = await _transactionService.GetByIdAsync(id);
            if (transaction == null)
            {
                return NotFound("Transacción no encontrada");
            }
            return Ok(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la transacción con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Obtiene el historial de transacciones de una billetera específica (últimas 50)
    /// </summary>
    [HttpGet("wallet/{walletId}")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetByWalletId(int walletId)
    {
        try
        {
            var transactions = await _transactionService.GetByWalletIdAsync(walletId);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las transacciones de la billetera {WalletId}", walletId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Obtiene el historial de transacciones de una billetera específica con paginación
    /// </summary>
    /// <param name="walletId">ID de la billetera</param>
    /// <param name="page">Número de página (por defecto 1)</param>
    /// <param name="pageSize">Tamaño de página (por defecto 20, máximo 100)</param>
    [HttpGet("wallet/{walletId}/paginated")]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetByWalletIdPaginated(
        int walletId, 
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 20)
    {
        try
        {
            // Validar parámetros
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;
            if (pageSize > 100) pageSize = 100; // Limitar tamaño máximo

            var transactions = await _transactionService.GetByWalletIdPaginatedAsync(walletId, page, pageSize);
            return Ok(transactions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las transacciones paginadas de la billetera {WalletId}, página {Page}, tamaño {PageSize}", 
                walletId, page, pageSize);
            return StatusCode(500, "Error interno del servidor");
        }
    }
}