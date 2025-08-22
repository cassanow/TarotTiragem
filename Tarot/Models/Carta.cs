using System.Text.Json.Serialization;

namespace Tarot.Models;

public class Carta
{
    [JsonPropertyName("name")]
    public string Nome { get; set; }

    [JsonPropertyName("meaning_up")]
    public string SignificadoNormal { get; set; }

    [JsonPropertyName("meaning_rev")]
    public string SignificadoInvertido { get; set; }

    [JsonPropertyName("image")]
    public string Imagem { get; set; }
}