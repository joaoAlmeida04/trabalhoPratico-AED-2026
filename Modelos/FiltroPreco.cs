using System;

class FiltroPreco
{
    public static Produto[] FiltrarPorFaixa(Produto[] produtos, decimal precoMinimo, decimal precoMaximo)
    {
        if (precoMinimo > precoMaximo)
        {
            decimal auxiliar = precoMinimo;
            precoMinimo = precoMaximo;
            precoMaximo = auxiliar;
        }

        int quantidade = 0;

        for (int i = 0; i < produtos.Length; i++)
        {
            if (produtos[i].Preco >= precoMinimo && produtos[i].Preco <= precoMaximo)
                quantidade++;
        }

        Produto[] resultado = new Produto[quantidade];
        int posicao = 0;

        for (int i = 0; i < produtos.Length; i++)
        {
            if (produtos[i].Preco >= precoMinimo && produtos[i].Preco <= precoMaximo)
            {
                resultado[posicao] = produtos[i];
                posicao++;
            }
        }

        return resultado;
    }
}
