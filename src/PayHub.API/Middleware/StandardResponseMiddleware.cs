using System.Text.Json;
using PayHub.Application.DTOs;

namespace PayHub.API.Middleware;

public class StandardResponseMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<StandardResponseMiddleware> _logger;

    public StandardResponseMiddleware(RequestDelegate next, ILogger<StandardResponseMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            // Solo procesar respuestas de API (no archivos estáticos, etc.)
            if (ShouldProcessResponse(context))
            {
                await ProcessResponse(context, originalBodyStream);
            }
            else
            {
                await CopyResponseToOriginalStream(responseBody, originalBodyStream);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in StandardResponseMiddleware");
            await HandleException(context, ex, originalBodyStream);
        }
    }

    private static bool ShouldProcessResponse(HttpContext context)
    {
        // Solo procesar respuestas de API (JSON)
        var contentType = context.Response.ContentType;
        var path = context.Request.Path.Value;
        
        return contentType?.Contains("application/json") == true ||
               (path?.StartsWith("/api/") == true && context.Response.StatusCode != 204);
    }

    private async Task ProcessResponse(HttpContext context, Stream originalBodyStream)
    {
        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
        
        var standardResponse = CreateStandardResponse(context, responseText);
        var jsonResponse = JsonSerializer.Serialize(standardResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        context.Response.ContentType = "application/json";
        context.Response.ContentLength = null;
        context.Response.Body = originalBodyStream;
        
        await context.Response.WriteAsync(jsonResponse);
    }

    private StandardResponseDto<object> CreateStandardResponse(HttpContext context, string responseText)
    {
        var transactionId = Guid.NewGuid().ToString();
        var isSuccess = context.Response.StatusCode >= 200 && context.Response.StatusCode < 300;
        
        object? data = null;
        string? message = null;

        if (!string.IsNullOrEmpty(responseText))
        {
            try
            {
                // Intentar deserializar la respuesta existente
                var existingData = JsonSerializer.Deserialize<object>(responseText);
                
                if (isSuccess)
                {
                    data = existingData;
                }
                else
                {
                    // Para errores, extraer el mensaje si es posible
                    if (existingData is JsonElement errorElement)
                    {
                        if (errorElement.TryGetProperty("message", out var messageProperty))
                        {
                            message = messageProperty.GetString();
                        }
                        else if (errorElement.TryGetProperty("title", out var titleProperty))
                        {
                            message = titleProperty.GetString();
                        }
                        else
                        {
                            message = responseText;
                        }
                    }
                    else
                    {
                        message = responseText;
                    }
                }
            }
            catch
            {
                // Si no se puede deserializar, usar como mensaje
                if (isSuccess)
                {
                    data = new
                    {
                        Items = new[] { responseText },
                        Pagination = (object?)null
                    };
                }
                else
                {
                    message = responseText;
                }
            }
        }
        else
        {
            // Respuesta vacía
            if (isSuccess)
            {
                data = new
                {
                    Items = Array.Empty<object>(),
                    Pagination = (object?)null
                };
            }
            else
            {
                message = GetDefaultErrorMessage(context.Response.StatusCode);
            }
        }

        object? responseData = null;
        if (data != null)
        {
            if (data is JsonElement element && element.ValueKind == JsonValueKind.Array)
            {
                // Es un array, usar estructura con items y pagination
                responseData = new StandardDataDto<object> { Items = data, Pagination = null };
            }
            else
            {
                // Es un objeto individual, usar directamente sin items/pagination
                responseData = data;
            }
        }

        return new StandardResponseDto<object>
        {
            TransactionId = transactionId,
            Status = isSuccess,
            Data = responseData,
            Message = isSuccess ? null : message
        };
    }

    private static string GetDefaultErrorMessage(int statusCode)
    {
        return statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            409 => "Conflict",
            500 => "Internal Server Error",
            _ => "An error occurred"
        };
    }

    private async Task HandleException(HttpContext context, Exception ex, Stream originalBodyStream)
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        context.Response.Body = originalBodyStream;

        var errorResponse = new StandardResponseDto<object>
        {
            TransactionId = Guid.NewGuid().ToString(),
            Status = false,
            Data = null,
            Message = "An unexpected error occurred"
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    private static async Task CopyResponseToOriginalStream(MemoryStream responseBody, Stream originalBodyStream)
    {
        responseBody.Seek(0, SeekOrigin.Begin);
        await responseBody.CopyToAsync(originalBodyStream);
    }
}