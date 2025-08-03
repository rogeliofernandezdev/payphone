using Microsoft.AspNetCore.Mvc;
using PayHub.Infrastructure.Services;
using PayHub.Application.Services;

namespace PayHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly IUserService _userService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IJwtService jwtService, IUserService userService, ILogger<AuthController> logger)
    {
        _jwtService = jwtService;
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Autentica un usuario y genera un token JWT
    /// </summary>
    /// <param name="request">Credenciales de login</param>
    /// <returns>Token JWT si las credenciales son válidas</returns>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            // Validación básica de credenciales
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
            {
                return BadRequest("Email y contraseña son requeridos");
            }

            // Autenticar usuario contra la base de datos
            var user = await _userService.AuthenticateAsync(request.Email, request.Password);
            if (user != null)
            {
                var token = _jwtService.GenerateToken(user.Id.ToString(), user.Email);
                
                _logger.LogInformation("Usuario {Email} autenticado exitosamente", request.Email);
                
                var loginResponse = new LoginResponse
                {
                    Token = token,
                    Email = user.Email,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60)
                };
                
                return Ok(loginResponse);
            }

            _logger.LogWarning("Intento de login fallido para {Email}", request.Email);
            return Unauthorized("Credenciales inválidas");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante el proceso de autenticación");
            return StatusCode(500, "Error interno del servidor");
        }
    }

    /// <summary>
    /// Valida si un token JWT es válido
    /// </summary>
    /// <param name="token">Token a validar</param>
    /// <returns>Información del token si es válido</returns>
    [HttpPost("validate")]
    public IActionResult ValidateToken([FromBody] ValidateTokenRequest request)
    {
        try
        {
            if (string.IsNullOrEmpty(request.Token))
            {
                return BadRequest("Token es requerido");
            }

            var principal = _jwtService.ValidateToken(request.Token);
            
            if (principal == null)
            {
                return Unauthorized("Token inválido");
            }

            var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var email = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

            var tokenInfo = new
            {
                valid = true,
                userId = userId,
                email = email
            };
            
            return Ok(tokenInfo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante la validación del token");
            return StatusCode(500, "Error interno del servidor");
        }
    }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class ValidateTokenRequest
{
    public string Token { get; set; } = string.Empty;
}