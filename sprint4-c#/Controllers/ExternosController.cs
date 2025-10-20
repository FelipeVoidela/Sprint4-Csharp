using Microsoft.AspNetCore.Mvc;
using sprint4_c_.Data;
using System.Net.Http.Json;

namespace sprint4_c_.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExternosController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public ExternosController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Exemplo de integracao com API publica ViaCEP para obter endereco por CEP.
    /// </summary>
    [HttpGet("viacep/{cep}")]
    public async Task<IActionResult> ViaCep(string cep)
    {
        var client = _httpClientFactory.CreateClient();
        var url = $"https://viacep.com.br/ws/{cep}/json/";
        var result = await client.GetFromJsonAsync<object>(url);
        return Ok(result);
    }
}
