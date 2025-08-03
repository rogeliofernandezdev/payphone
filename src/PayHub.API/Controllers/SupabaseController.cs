using Microsoft.AspNetCore.Mvc;
using PayHub.Infrastructure.Services;

namespace PayHub.API.Controllers;

/// <summary>
/// Controlador para demostrar el uso del cliente de Supabase
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SupabaseController : ControllerBase
{
    private readonly ISupabaseService _supabaseService;
    private readonly ILogger<SupabaseController> _logger;

    public SupabaseController(ISupabaseService supabaseService, ILogger<SupabaseController> logger)
    {
        _supabaseService = supabaseService;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene información de conexión de Supabase
    /// </summary>
    /// <returns>Estado de la conexión</returns>
    [HttpGet("connection-info")]
    public async Task<IActionResult> GetConnectionInfo()
    {
        try
        {
            var client = await _supabaseService.GetInitializedClientAsync();
            
            return Ok(new
            {
                Status = "Connected",
                IsInitialized = true,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al conectar con Supabase");
            return StatusCode(500, new
            {
                Status = "Error",
                Message = "No se pudo conectar con Supabase",
                Error = ex.Message
            });
        }
    }

    /// <summary>
    /// Verifica el estado del cliente de Supabase
    /// </summary>
    /// <returns>Estado del cliente</returns>
    [HttpGet("health")]
    public IActionResult GetHealth()
    {
        try
        {
            var client = _supabaseService.GetClient();
            
            return Ok(new
            {
                Status = "Healthy",
                ClientCreated = client != null,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al verificar el estado de Supabase");
            return StatusCode(500, new
            {
                Status = "Unhealthy",
                Message = "Error al verificar el cliente de Supabase",
                Error = ex.Message
            });
        }
    }
}