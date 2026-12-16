namespace EmbeddingsEstudo;

// ============================================================
// PASSO 2 - SEMELHANCA ENTRE TEXTOS
// Mesmo significado sem palavra em comum tem que pontuar
// alto, assunto diferente tem que pontuar baixo e a frase
// contra ela mesma tem que dar 1. O nomic-embed-text pede
// prefixo de tarefa: search_query na pergunta e
// search_document no documento guardado.
// ============================================================
public static class Passo2Similaridade
{
    public static async Task ExecutarAsync(OllamaEmbeddings embeddings)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 2: similaridade de cosseno ===");

        var cancelar = await embeddings.GerarAsync(
            "search_query: O cliente quer cancelar a conta");
        var encerramento = await embeddings.GerarAsync(
            "search_document: Encerramento de cadastro solicitado pelo cliente");
        var bolo = await embeddings.GerarAsync(
            "search_document: Receita de bolo de cenoura com cobertura de chocolate");

        Console.WriteLine($"Cancelar x Encerramento: {Similaridade.Cosseno(cancelar, encerramento):F4}");
        Console.WriteLine($"Cancelar x Bolo:         {Similaridade.Cosseno(cancelar, bolo):F4}");
        Console.WriteLine($"Cancelar x Cancelar:     {Similaridade.Cosseno(cancelar, cancelar):F4}");

        var cancelEn = await embeddings.GerarAsync(
            "search_query: The customer wants to cancel the account");
        var closureEn = await embeddings.GerarAsync(
            "search_document: Account closure requested by the customer");
        var cakeEn = await embeddings.GerarAsync(
            "search_document: Carrot cake recipe with chocolate frosting");

        Console.WriteLine();
        Console.WriteLine($"Cancel x Closure (ingles): {Similaridade.Cosseno(cancelEn, closureEn):F4}");
        Console.WriteLine($"Cancel x Cake (ingles):    {Similaridade.Cosseno(cancelEn, cakeEn):F4}");
    }
}