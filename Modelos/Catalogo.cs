using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class Catalogo
{
    private Dictionary<string, Produto> produtos;

    public Catalogo()
    {
        produtos = new Dictionary<string, Produto>();
    }

    public void AdicionarProduto(string sku, Produto p)
    {
        if (produtos.ContainsKey(p.CodigoSku))
        {
            throw new Exception("Erro! Elemento já existe dentro do catalogo.");
        }
        else
        {
            produtos.Add(sku, p);
        }
    }
    public Produto BuscarPorSKU(string sku)
    {

        if (produtos.ContainsKey(sku))
        {
            return produtos[sku];
        }
        else
        {
            throw new Exception("Erro! Produto não Encontrado!");
        }
    }
    public int QuantidadeProdutos()
    {
        return produtos.Count();
    }

    public bool ContemChave(string chave)
    {
        return produtos.ContainsKey(chave);
    }

    //fazer metodo pareciso com o da linha 32
}
