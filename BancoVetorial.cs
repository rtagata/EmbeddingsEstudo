using System.Net.Http.Json;
using System.Text.Json;

namespace EmbeddingsEstudo;

// ============================================================
// PASSO 4 - BANCO VETORIAL
// Cliente do Qdrant por REST: cria colecao, indexa pontos
// com vetor e payload, e busca os vizinhos mais parecidos.
// A conta de cosseno agora roda no banco, com indice.
// ============================================================
public class BancoVetorial
{
    private const string Url = "http://localhost:6333";
    private const string Colecao = "ajuda";
    private readonly HttpClient _http;

    public BancoVetorial(HttpClient http) => _http = http;

    public async Task RecriarColecaoAsync(int dimensoes)
    {
        await _http.DeleteAsync($"{Url}/collections/{Colecao}");

        var resposta = await _http.PutAsJsonAsync(
            $"{Url}/collections/{Colecao}",
            new { vectors = new { size = dimensoes, distance = "Cosine" } });
        resposta.EnsureSuccessStatusCode();
    }

    public async Task IndexarAsync(int id, float[] vetor, string texto)
    {
        var resposta = await _http.PutAsJsonAsync(
            $"{Url}/collections/{Colecao}/points?wait=true",
            new
            {
                points = new[]
                {
                    new { id, vector = vetor, payload = new { texto } }
                }
            });
        resposta.EnsureSuccessStatusCode();
    }

    public async Task<List<(double Pontuacao, string Texto)>> BuscarAsync(float[] vetor, int limite)
    {
        var resposta = await _http.PostAsJsonAsync(
            $"{Url}/collections/{Colecao}/points/search",
            new { vector = vetor, limit = limite, with_payload = true });
        resposta.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync());
        var resultados = new List<(double, string)>();

        foreach (var item in json.RootElement.GetProperty("result").EnumerateArray())
        {
            var pontuacao = item.GetProperty("score").GetDouble();
            var texto = item.GetProperty("payload").GetProperty("texto").GetString()!;
            resultados.Add((pontuacao, texto));
        }

        return resultados;
    }
}