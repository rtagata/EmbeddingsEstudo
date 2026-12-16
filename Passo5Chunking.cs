namespace EmbeddingsEstudo;

// ============================================================
// PASSO 5 - CHUNKING
// Documento longo vira pedacos por assunto, respeitando
// frase e com sobreposicao por frase inteira, um embedding
// por pedaco. A busca devolve o trecho certo, nao o
// documento inteiro, e o validador confere sozinho.
// ============================================================
public static class Passo5Chunking
{
    public static async Task ExecutarAsync(OllamaEmbeddings embeddings, BancoVetorial banco)
    {
        Console.WriteLine();
        Console.WriteLine("=== Passo 5: chunking ===");

        const string documento = """
            Para cancelar sua conta, acesse Configuracoes, depois Conta e por fim Encerrar conta. O sistema pede sua senha para confirmar a identidade antes de concluir o cancelamento.

            O cancelamento e imediato e irreversivel. Depois de confirmado, nao e possivel reativar a conta nem recuperar o historico de pedidos, pontos e beneficios acumulados.

            Seus dados pessoais sao excluidos dos nossos servidores em ate 30 dias apos o cancelamento, conforme a LGPD. Notas fiscais sao mantidas pelo prazo legal de 5 anos.

            Se mudar de ideia, voce pode criar uma conta nova com o mesmo e-mail apos a exclusao completa dos dados. A conta nova comeca do zero, sem relacao com a anterior.
            """;

        var trechos = DividirEmTrechos(documento, tamanhoMaximo: 160, sobreposicao: 40);
        Console.WriteLine($"Documento quebrado em {trechos.Count} trechos:");
        foreach (var trecho in trechos)
            Console.WriteLine($"  - {trecho}");

        ValidadorBusca.ValidarTrechos(trechos);

        await banco.RecriarColecaoAsync(1024);

        for (var i = 0; i < trechos.Count; i++)
        {
            var vetor = await embeddings.GerarAsync($"search_document: {trechos[i]}");
            await banco.IndexarAsync(i + 1, vetor, trechos[i]);
        }

        await BuscarAsync(embeddings, banco, "posso reativar a conta depois de cancelar?");
        await BuscarAsync(embeddings, banco, "quanto tempo demora para excluir meus dados?");

        await ValidadorBusca.ValidarBuscasAsync(embeddings, banco);
    }

    private static List<string> DividirEmTrechos(string documento, int tamanhoMaximo, int sobreposicao)
    {
        var frases = documento
            .Split(['.', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(f => f + ".")
            .ToList();

        var trechos = new List<string>();
        var atual = new List<string>();

        foreach (var frase in frases)
        {
            var tamanhoAtual = string.Join(" ", atual).Length;

            if (tamanhoAtual + frase.Length + 1 > tamanhoMaximo && atual.Count > 0)
            {
                trechos.Add(string.Join(" ", atual));

                // Sobreposicao por frase inteira: repete a ultima
                // frase do trecho anterior, sem cortar no meio.
                atual = [atual[^1], frase];
            }
            else
            {
                atual.Add(frase);
            }
        }

        if (atual.Count > 0)
            trechos.Add(string.Join(" ", atual));

        return trechos;
    }

    private static async Task BuscarAsync(
        OllamaEmbeddings embeddings, BancoVetorial banco, string pergunta)
    {
        var vetorPergunta = await embeddings.GerarAsync($"search_query: {pergunta}");
        var resultados = await banco.BuscarAsync(vetorPergunta, 2);

        Console.WriteLine();
        Console.WriteLine($"Pergunta: {pergunta}");
        foreach (var (pontuacao, texto) in resultados)
            Console.WriteLine($"  {pontuacao:F4}  {texto}");
    }
}