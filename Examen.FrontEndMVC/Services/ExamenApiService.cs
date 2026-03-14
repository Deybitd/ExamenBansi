using System.Text;
using System.Text.Json;
using Examen.Application.DTOs;
using Examen.Application.Interfaces;

namespace Examen.FrontEndMVC.Services;

public class ExamenApiService : IExamenService
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ExamenApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ExamenDto>> ConsultarExamen()
    {
        var response = await _httpClient.GetAsync("api/examen");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<ExamenDto>>(json, JsonOptions)
            ?? Enumerable.Empty<ExamenDto>();
    }

    public async Task<OperationResponseDto> AgregarExamen(ExamenDto dto)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("api/examen", content);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<OperationResponseDto>(json, JsonOptions)
            ?? new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "Error deserializando respuesta" };
    }

    public async Task<OperationResponseDto> ActualizarExamen(ExamenDto dto)
    {
        var content = new StringContent(
            JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

        var response = await _httpClient.PutAsync("api/examen", content);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<OperationResponseDto>(json, JsonOptions)
            ?? new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "Error deserializando respuesta" };
    }

    public async Task<OperationResponseDto> EliminarExamen(int idExamen)
    {
        var response = await _httpClient.DeleteAsync($"api/examen/{idExamen}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<OperationResponseDto>(json, JsonOptions)
            ?? new OperationResponseDto { CodigoRetorno = -1, DescripcionRetorno = "Error deserializando respuesta" };
    }
}
