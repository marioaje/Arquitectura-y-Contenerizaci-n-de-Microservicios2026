
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/cuentas")]
public class CuentasGatewayController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CuentasGatewayController(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // GET /api/cuentas
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return await ReenviarGet("api/cuentas");
    }

    // GET /api/cuentas/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id)
    {
        return await ReenviarGet($"api/cuentas/{id}");
    }

    // GET /api/cuentas/1/saldo
    [HttpGet("{id:int}/saldo")]
    public async Task<IActionResult> Saldo(int id)
    {
        return await ReenviarGet($"api/cuentas/{id}/saldo");
    }

    // GET /api/cuentas/operaciones/{guid}
    [HttpGet("operaciones/{id:guid}")]
    public async Task<IActionResult> Operacion(Guid id)
    {
        return await ReenviarGet($"api/cuentas/operaciones/{id}");
    }

    private async Task<IActionResult> ReenviarGet(string ruta)
    {
        var cliente = _httpClientFactory.CreateClient("CuentasApi");

        try
        {
            using var respuesta = await cliente.GetAsync(ruta);

            var contenido = await respuesta.Content.ReadAsStringAsync();

            return new ContentResult
            {
                Content = contenido,
                ContentType = respuesta.Content.Headers.ContentType?.ToString()
                    ?? "application/json",
                StatusCode = (int)respuesta.StatusCode
            };
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new
            {
                mensaje = "No se pudo conectar con CuentasApi"
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(504, new
            {
                mensaje = "CuentasApi no respondió a tiempo"
            });
        }
    }
}
