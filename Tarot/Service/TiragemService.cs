using System.Text.Json;
using Tarot.Interface;
using Tarot.Models;

namespace Tarot.Service;

public class TiragemService : ITiragemService
{
    public async Task<List<Carta>> GetCartas()
    {
        var url = "https://tarotapi.dev/api/v1/cards/random?n=3";
        var client = new HttpClient();
        var response = await client.GetAsync(url);
        
        response.EnsureSuccessStatusCode();
        
        var json = await response.Content.ReadAsStringAsync();
        
        var resultado = JsonSerializer.Deserialize<CartaResponse>(json);

        return resultado.Cartas;
    }
}