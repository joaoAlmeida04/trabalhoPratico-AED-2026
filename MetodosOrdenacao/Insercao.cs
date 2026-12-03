using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class Insercao
{
    public static void OrdenarProdutos(Produto[] produtos, int criterio)
    {
        for (int i = 1; i < produtos.Length; i++)
        {
            Produto atual = produtos[i];
            int j = i - 1;
            while (j >= 0 && CompararProdutos(produtos[j], atual, criterio) > 0)
            {
                produtos[j + 1] = produtos[j];
                j--;
            }
            produtos[j + 1] = atual;
        }
    }

    private static int CompararProdutos(Produto a, Produto b, int criterio)
    {
        if (criterio == 2)
            return a.PesoEmGramas.CompareTo(b.PesoEmGramas);
        if (criterio == 3)
            return a.Preco.CompareTo(b.Preco);
        return string.Compare(a.Nome, b.Nome, StringComparison.CurrentCultureIgnoreCase);
    }

    internal static void OrdenarPacotes(Pacote[] pacotes, int criterio)
    {
        for (int i = 1; i < pacotes.Length; i++)
        {
            Pacote atual = pacotes[i];
            int j = i - 1;
            while (j >= 0 && CompararPedidos(pacotes[j].Pedido, atual.Pedido, criterio) > 0)
            {
                pacotes[j + 1] = pacotes[j];
                j--;
            }
            pacotes[j + 1] = atual;
        }
    }

    private static int CompararPedidos(Pedido a, Pedido b, int criterio)
    {
        if (criterio == 2)
            return a.PesoTotal().CompareTo(b.PesoTotal());
        if (criterio == 3)
            return a.ValorTotal().CompareTo(b.ValorTotal());
        return string.Compare(a.NomeCliente, b.NomeCliente, StringComparison.CurrentCultureIgnoreCase);
    }

    int[] array;
    public Insercao(int tamanho)
    {
        array = new int[tamanho];
        Ordernar();
    }

    public void Ordernar()
    {
        for (int i = 1; i < array.Length; i++)
        {
            int tmp = array[i];
            int j = i - 1;
            while ((j >= 0) && (array[j] > tmp))
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = tmp;
        }
    }
}
