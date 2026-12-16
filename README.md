# EmbeddingsEstudo

Estudo de embeddings e banco vetorial em C# / .NET 10, parte da trilha de aplicações profissionais de LLM. É a base do RAG: transformar texto em vetor, guardar em banco vetorial e buscar por significado. Tudo grátis e local, sem API paga.

## Tecnologias

- C# / .NET 10
- JetBrains Rider
- Ollama local, modelo de embedding bge-m3, multilíngue, vetor de 1024 dimensões
- Qdrant em Docker, banco vetorial com busca por similaridade de cosseno

## Estrutura

Cada passo da lição em um arquivo, `Program.cs` só chama os passos em ordem.

- `OllamaEmbeddings.cs` - cliente reutilizável que transforma texto em vetor pelo Ollama
- `Similaridade.cs` - similaridade de cosseno entre dois vetores
- `BancoVetorial.cs` - cliente do Qdrant por REST: coleção, indexação e busca
- `ValidadorBusca.cs` - validador automático de qualidade dos trechos e da busca
- `Passo1Embedding.cs` até `Passo5Chunking.cs` - um arquivo por passo

## O que é cada passo

### Passo 1 - O que é embedding

Computador não entende significado, entende número. Embedding é a ponte: o modelo lê um texto e devolve um vetor de números que representa o significado. Textos parecidos geram vetores parecidos. Neste passo, frases viram vetores pelo Ollama local e a gente confere dimensões, primeiros valores e norma. O vetor vem sem normalizar, norma bem acima de 1, o que importa no passo seguinte.

### Passo 2 - Similaridade de cosseno

Como medir se dois vetores têm significado parecido: similaridade de cosseno, que compara a direção ignorando o tamanho, dividindo o produto escalar pelas normas. Perto de 1, mesmo significado; perto de 0, sem relação. É a conta que todo banco vetorial faz por dentro. Lições do teste: o modelo nomic-embed-text pede prefixo de tarefa, search_query na pergunta e search_document no documento, e sem prefixo a busca em português errava; e modelo treinado principalmente em inglês separa pior em português.

### Passo 3 - Busca semântica na mão

Juntando tudo: documentos de uma central de ajuda viram embedding uma vez, a pergunta vira embedding na hora, e o ranking sai do cosseno contra todos, top 3. Pergunta escrita com palavra diferente encontra o documento certo pelo significado, onde busca por palavra-chave falharia. É o coração do RAG, ainda com a lista na memória.

### Passo 4 - Banco vetorial, Qdrant

Lista na memória não escala nem persiste. O Qdrant, gratuito e em Docker, guarda os vetores em volume junto com o texto original como payload e busca os vizinhos mais parecidos com índice, sem varrer a base inteira. Coleção criada declarando dimensão do vetor e distância de cosseno, indexação por upsert com id fixo, busca devolvendo pontuação e texto já ordenados. A conta do Passo 2 muda de lugar: quem calcula é o banco.

### Passo 5 - Chunking e validador automático

Documento longo não vira um embedding só, porque o vetor viraria média de todos os assuntos. Chunking quebra o documento em pedaços por assunto, respeitando frase inteira e com sobreposição da última frase do trecho anterior, um embedding por pedaço. Sobreposição por caractere corta frase no meio e polui o vetor; por frase inteira, não. Junto entra um validador automático, um eval mínimo: casos conhecidos de pergunta e trecho esperado conferidos sozinhos, mais checagem de trecho sem fragmento. Foi o validador que provou a troca de modelo: com nomic-embed-text, a busca em português acertava 2 de 4; com bge-m3, multilíngue e também gratuito e local, 4 de 4. Modelo se escolhe pelo idioma e pelo dado, medindo.

### Passo 6 - Fechamento e publicação

Este README explicando cada passo, conferência do que entra no commit e publicação no GitHub.

## Como rodar

Requer Ollama local com o modelo bge-m3 e Qdrant em Docker:

    ollama pull bge-m3
    docker run -d --name qdrant-estudo -p 6333:6333 -v qdrant-estudo-dados:/qdrant/storage qdrant/qdrant
    dotnet run

## Próximo tema da trilha

RAG: pipeline de ingestão de documentos, PDF e página web, busca nos trechos e resposta do LLM com base no que foi recuperado, citando a fonte.