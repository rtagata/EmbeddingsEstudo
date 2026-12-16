namespace EmbeddingsEstudo;

// ============================================================
// PASSO 3 - BUSCA SEMANTICA NA MAO
// Documentos viram embedding uma vez, a pergunta vira
// embedding na hora, e o ranking sai do cosseno contra
// todos, top 3. E o coracao do RAG, ainda sem banco.
// ============================================================
public static class Passo3BuscaSemantica
{
    private record Documento(string Texto, float[] Vetor);

    public static async Task ExecutarAsync(OllamaEmbeddings embeddings)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 3: busca semantica ===");

        string[] textos =
        [
            "Para cancelar sua conta, acesse Configuracoes, Conta e depois Encerrar conta. O cancelamento e imediato e irreversivel.",
            "Esqueceu a senha? Clique em Esqueci minha senha na tela de login e siga o link enviado para o seu e-mail para redefinir.",
            "A segunda via do boleto pode ser emitida na area Financeiro, em Faturas, escolhendo o mes desejado.",
            "O prazo de entrega e de 3 a 5 dias uteis apos a confirmacao do pagamento. O rastreio chega por e-mail.",
            "Produtos com defeito podem ser trocados em ate 90 dias, dentro da garantia, com a nota fiscal.",
            "Nosso atendimento funciona de segunda a sexta, das 8h as 18h, exceto feriados."
        ];

        var documentos = new List<Documento>();
        foreach (var texto in textos)
        {
            var vetor = await embeddings.GerarAsync($"search_document: {texto}");
            documentos.Add(new Documento(texto, vetor));
        }

        await BuscarAsync(embeddings, documentos, "quero encerrar minha conta");
        await BuscarAsync(embeddings, documentos, "esqueci minha senha");
        await BuscarAsync(embeddings, documentos, "meu pedido ainda nao chegou");
    }

    private static async Task BuscarAsync(
        OllamaEmbeddings embeddings, List<Documento> documentos, string pergunta)
    {
        var vetorPergunta = await embeddings.GerarAsync($"search_query: {pergunta}");

        var ranking = documentos
            .Select(d => new { d.Texto, Pontuacao = Similaridade.Cosseno(vetorPergunta, d.Vetor) })
            .OrderByDescending(r => r.Pontuacao)
            .Take(3);

        Console.WriteLine();
        Console.WriteLine($"Pergunta: {pergunta}");
        foreach (var item in ranking)
            Console.WriteLine($"  {item.Pontuacao:F4}  {item.Texto}");
    }
}