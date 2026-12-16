using EmbeddingsEstudo;

using var http = new HttpClient();
var embeddings = new OllamaEmbeddings(http);

await Passo1Embedding.ExecutarAsync(embeddings);

await Passo2Similaridade.ExecutarAsync(embeddings);

await Passo3BuscaSemantica.ExecutarAsync(embeddings);

var banco = new BancoVetorial(http);
await Passo4BancoVetorial.ExecutarAsync(embeddings, banco);

await Passo5Chunking.ExecutarAsync(embeddings, banco);