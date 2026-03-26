using System.Text.Json;
using dotnet_cep_api.Models;

namespace dotnet_cep_api.Services;

public class CepService
{
    private readonly HttpClient _httpClient;

    public CepService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CepResponse?> GetCep(string cep)
    {
        if (string.IsNullOrWhiteSpace(cep))
        {
            return null;
        }

        var sanitizedCep = new string(cep.Where(char.IsDigit).ToArray());

        if (sanitizedCep.Length != 8)
        {
            return null;
        }

        try
        {
            using var response = await _httpClient.GetAsync($"https://viacep.com.br/ws/{sanitizedCep}/json/");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            await using var contentStream = await response.Content.ReadAsStreamAsync();

            var cepResponse = await JsonSerializer.DeserializeAsync<CepResponse>(
                contentStream,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (cepResponse is null || cepResponse.Erro)
            {
                return null;
            }

            return cepResponse;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
