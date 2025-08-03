using Microsoft.AspNetCore.Mvc;
using PayHub.Application.DTOs;
using PayHub.Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;

namespace PayHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WalletsController : ControllerBase
{
    private readonly IWalletService _walletService;
    private readonly ILogger<WalletsController> _logger;

    public WalletsController(IWalletService walletService, ILogger<WalletsController> logger)
    {
        _walletService = walletService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las billeteras
    /// </summary>
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<WalletDto>>> GetAll()
    {
        try
        {
            var wallets = await _walletService.GetAllAsync();
            return Ok(wallets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener todas las billeteras");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Obtiene una billetera por ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<WalletDto>> GetById(int id)
    {
        try
        {
            var wallet = await _walletService.GetByIdAsync(id);
            if (wallet == null)
            {
                return NotFound("Billetera no encontrada");
            }
            return Ok(wallet);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la billetera con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Obtiene las billeteras de un usuario
    /// </summary>
    [HttpGet("user/{userId}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<WalletDto>>> GetByUserId(int userId)
    {
        try
        {
            var wallets = await _walletService.GetByUserIdAsync(userId);
            return Ok(wallets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las billeteras del usuario {UserId}", userId);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Crea una nueva billetera
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<WalletDto>> Create([FromBody] CreateWalletDto createWalletDto)
    {
        try
        {
            var wallet = await _walletService.CreateAsync(createWalletDto);
            return CreatedAtAction(nameof(GetById), new { id = wallet.Id }, wallet);
        }
        catch (ValidationException ex)
        {
            return BadRequest(string.Join(", ", ex.Errors.Select(e => e.ErrorMessage)));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la billetera");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Actualiza una billetera existente
    /// </summary>
    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<WalletDto>> Update(int id, [FromBody] UpdateWalletDto updateWalletDto)
    {
        try
        {
            var wallet = await _walletService.UpdateAsync(id, updateWalletDto);
            return Ok(wallet);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar la billetera con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Elimina una billetera
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _walletService.DeleteAsync(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar la billetera con ID {Id}", id);
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Realiza una transferencia entre billeteras
    /// </summary>
    [HttpPost("transfer")]
    [Authorize]
    public async Task<ActionResult> Transfer([FromBody] TransferDto transferDto)
    {
        try
        {
            var result = await _walletService.TransferAsync(transferDto);
            if (result)
            {
                return Ok(new { message = "Transferencia realizada exitosamente" });
            }
            return BadRequest("No se pudo realizar la transferencia");
        }
        catch (ValidationException ex)
        {
            return BadRequest(string.Join(", ", ex.Errors.Select(e => e.ErrorMessage)));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al realizar la transferencia");
            return StatusCode(500, "Error interno del servidor");
        }
    }
}