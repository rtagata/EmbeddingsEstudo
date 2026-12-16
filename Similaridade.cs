namespace EmbeddingsEstudo;

// ============================================================
// PASSO 2 - SIMILARIDADE DE COSSENO
// Compara a direcao de dois vetores, ignorando o tamanho:
// perto de 1, significado parecido; perto de 0, sem relacao.
// Dividir pelas normas resolve vetor nao normalizado.
// ============================================================
public static class Similaridade
{
    public static double Cosseno(float[] a, float[] b)
    {
        double produto = 0, normaA = 0, normaB = 0;

        for (var i = 0; i < a.Length; i++)
        {
            produto += (double)a[i] * b[i];
            normaA += (double)a[i] * a[i];
            normaB += (double)b[i] * b[i];
        }

        return produto / (Math.Sqrt(normaA) * Math.Sqrt(normaB));
    }
}