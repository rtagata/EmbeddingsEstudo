namespace EmbeddingsEstudo;

// ============================================================
// PASSO 1 - O QUE E EMBEDDING
// Texto vira vetor: quantas dimensoes, primeiros valores
// e norma. Significado parecido gera vetor parecido,
// e e isso que a busca semantica usa depois.
// ============================================================
public static class Passo1Embedding
{
    public static async Task ExecutarAsync(OllamaEmbeddings embeddings)
    {
        Console.WriteLine("=== Passo 1: o que e embedding ===");

        string[] frases =
        [
            "O cliente quer cancelar a conta",
            "Encerramento de cadastro solicitado",
            "Receita de bolo de cenoura com chocolate"
        ];

        foreach (var frase in frases)
        {
            var vetor = await embeddings.GerarAsync(frase);
            var norma = Math.Sqrt(vetor.Sum(v => (double)v * v));

            Console.WriteLine();
            Console.WriteLine($"Frase: {frase}");
            Console.WriteLine($"Dimensoes: {vetor.Length}");
            Console.WriteLine($"Primeiros valores: {string.Join(", ", vetor.Take(5).Select(v => v.ToString("F4")))}");
            Console.WriteLine($"Norma: {norma:F4}");
        }
    }
}