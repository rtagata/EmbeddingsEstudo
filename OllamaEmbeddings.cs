using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace EmbeddingsEstudo;

// ============================================================
// PASSO 1 - O QUE E EMBEDDING
// Cliente reutilizavel que chama o Ollama local e transforma
// texto em vetor de numeros, o embedding.
// ============================================================
public class OllamaEmbeddings
{
    private readonly HttpClient _http;

    public OllamaEmbeddings(HttpClient http) => _http = http;

    public async Task<float[]> GerarAsync(string texto)
    {
        var pedido = new { model = "bge-m3", prompt = texto };

        var resposta = await _http.PostAsJsonAsync(
            "http://localhost:11434/api/embeddings", pedido);
        resposta.EnsureSuccessStatusCode();

        var dados = await resposta.Content.ReadFromJsonAsync<RespostaEmbedding>();
        return dados!.Embedding;
    }

    private record RespostaEmbedding(
        [property: JsonPropertyName("embedding")] float[] Embedding);
}