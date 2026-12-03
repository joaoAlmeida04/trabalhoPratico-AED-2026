using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class Catalogo
{
    private Dictionary<string, Produto> produtos;
    private AVL avl = new AVL();
    private ArvoreCategorias arvoreCat = new ArvoreCategorias();
    private LogService log;

    public Catalogo(LogService log)
    {
        produtos = new Dictionary<string, Produto>();
        this.log = log;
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
            avl.Inserir(p);
            arvoreCat.Inserir(p);
            log.Registrar("Adicionar Produtos no Catalogo");
        }
    }
    public Produto RemoverProduto(string sku)
    {
        Produto pRemovido;
        if (produtos.ContainsKey(sku))
        {
            pRemovido = produtos[sku];
            produtos.Remove(sku);
            avl.Remover(pRemovido);
            arvoreCat.Remover(pRemovido.Categoria, pRemovido);
            log.Registrar("Remover Produtos do Catalogo");
            return pRemovido;
        }
        else
        {
            throw new Exception("Erro! Produto não Encontrado!");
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

    public void ListarTodosOsProdutos()
    {
        Console.WriteLine("====================================================================");
        foreach (Produto p in produtos.Values)
            Console.WriteLine(p.ToString() + " ");
        Console.WriteLine("====================================================================");
    }

    public void BuscarPorCategoria(string categoria)
    {
        Console.WriteLine("====================================================================");

        Produto[] arrayP = arvoreCat.BuscarPorCategoria(categoria);
        for (int i = 0; i < arrayP.Length; i++)
        {
            Console.WriteLine($"{arrayP[i].CodigoSku} || a{arrayP[i].Nome} || {arrayP[i].Categoria} || {arrayP[i].Categoria}");
        }
        Console.WriteLine("====================================================================");

    }
}
