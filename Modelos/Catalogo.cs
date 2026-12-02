using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class Catalogo
{
    Dictionary<string, Produto> produtos;

    public Catalogo()
    {
        //inicializar o dicitionary e carregar com o csv
        produtos = new Dictionary<string, Produto>();
    }

    public void AdicionarProduto(Produto p)
    {
        if (produtos.ContainsKey(p.CodigoSku))
        {
            throw new Exception("Erro! Elemento já existe dentro do catalogo.");
        }
        else
        {
            produtos.Add(p.CodigoSku, p);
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
    
}
