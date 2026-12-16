namespace EmbeddingsEstudo;

// ============================================================
// PASSO 4 - BANCO VETORIAL NA PRATICA
// Mesmos documentos do Passo 3, agora indexados no Qdrant
// uma vez e buscados pelo vetor da pergunta. Fechar o
// programa nao apaga nada: vetor persistido em volume.
// ============================================================
public static class Passo4BancoVetorial
{
    public static async Task ExecutarAsync(OllamaEmbeddings embeddings, BancoVetorial banco)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 4: banco vetorial Qdrant ===");

        string[] textos =
        [
            "Para cancelar sua conta, acesse Configuracoes, Conta e depois Encerrar conta. O cancelamento e imediato e irreversivel.",
            "Esqueceu a senha? Clique em Esqueci minha senha na tela de login e siga o link enviado para o seu e-mail para redefinir.",
            "A segunda via do boleto pode ser emitida na area Financeiro, em Faturas, escolhendo o mes desejado.",
            "O prazo de entrega e de 3 a 5 dias uteis apos a confirmacao do pagamento. O rastreio chega por e-mail.",
            "Produtos com defeito podem ser trocados em ate 90 dias, dentro da garantia, com a nota fiscal.",
            "Nosso atendimento funciona de segunda a sexta, das 8h as 18h, exceto feriados."
        ];

        await banco.RecriarColecaoAsync(1024);

        for (var i = 0; i < textos.Length; i++)
        {
            var vetor = await embeddings.GerarAsync($"search_document: {textos[i]}");
            await banco.IndexarAsync(i + 1, vetor, textos[i]);
        }

        Console.WriteLine($"{textos.Length} documentos indexados no Qdrant.");

        await BuscarAsync(embeddings, banco, "quero encerrar minha conta");
        await BuscarAsync(embeddings, banco, "meu pedido ainda nao chegou");
    }

    private static async Task BuscarAsync(
        OllamaEmbeddings embeddings, BancoVetorial banco, string pergunta)
    {
        var vetorPergunta = await embeddings.GerarAsync($"search_query: {pergunta}");
        var resultados = await banco.BuscarAsync(vetorPergunta, 3);

        Console.WriteLine();
        Console.WriteLine($"Pergunta: {pergunta}");
        foreach (var (pontuacao, texto) in resultados)
            Console.WriteLine($"  {pontuacao:F4}  {texto}");
    }
}