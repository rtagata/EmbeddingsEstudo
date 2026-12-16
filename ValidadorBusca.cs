namespace EmbeddingsEstudo;

// ============================================================
// VALIDADOR AUTOMATICO DE BUSCA (EVAL MINIMO)
// Casos conhecidos de pergunta e trecho esperado conferidos
// sozinhos: mudou chunking ou modelo, o validador acusa se
// a busca piorou, sem ninguem ler ranking na mao.
// ============================================================
public static class ValidadorBusca
{
    private record Caso(string Pergunta, string TrechoEsperado);

    public static void ValidarTrechos(List<string> trechos)
    {
        Console.WriteLine();
        Console.WriteLine("=== Validador: qualidade dos trechos ===");

        var falhas = 0;

        foreach (var trecho in trechos)
        {
            if (string.IsNullOrWhiteSpace(trecho))
            {
                Console.WriteLine("FALHOU: trecho vazio");
                falhas++;
            }
            else if (!char.IsUpper(trecho.TrimStart()[0]))
            {
                Console.WriteLine($"FALHOU: trecho comeca com fragmento: {trecho}");
                falhas++;
            }
        }

        Console.WriteLine(falhas == 0
            ? $"PASSOU: {trechos.Count} trechos, nenhum fragmento"
            : $"FALHOU: {falhas} problema(s) nos trechos");
    }

    public static async Task ValidarBuscasAsync(OllamaEmbeddings embeddings, BancoVetorial banco)
    {
        Console.WriteLine();
        Console.WriteLine("=== Validador: qualidade da busca ===");

        Caso[] casos =
        [
            new("posso reativar a conta depois de cancelar?", "irreversivel"),
            new("quanto tempo demora para excluir meus dados?", "30 dias"),
            new("preciso de senha para cancelar?", "pede sua senha"),
            new("posso criar outra conta com o mesmo e-mail?", "conta nova")
        ];

        var falhas = 0;

        foreach (var caso in casos)
        {
            var vetor = await embeddings.GerarAsync($"search_query: {caso.Pergunta}");
            var resultados = await banco.BuscarAsync(vetor, 1);
            var primeiro = resultados[0];

            if (primeiro.Texto.Contains(caso.TrechoEsperado, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"PASSOU ({primeiro.Pontuacao:F4}): {caso.Pergunta}");
            }
            else
            {
                Console.WriteLine($"FALHOU ({primeiro.Pontuacao:F4}): {caso.Pergunta}");
                Console.WriteLine($"  Esperado conter: {caso.TrechoEsperado}");
                Console.WriteLine($"  Veio: {primeiro.Texto}");
                falhas++;
            }
        }

        Console.WriteLine(falhas == 0
            ? $"PASSOU: {casos.Length} de {casos.Length} buscas certas"
            : $"FALHOU: {falhas} de {casos.Length} buscas erradas");
    }
}