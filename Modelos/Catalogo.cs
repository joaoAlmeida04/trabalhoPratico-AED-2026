using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class Catalogo
{
    private Dictionary<string, Produto> produtos;
    private AVL avl = new AVL();
    private ArvoreCategorias categorias = new ArvoreCategorias();
    private LogService log;

    public Catalogo(LogService log)
    {
        produtos = new Dictionary<string, Produto>(StringComparer.OrdinalIgnoreCase);
        this.log = log;
    }

    public void AdicionarProduto(string sku, Produto p, bool registrar = true)
    {
        if (!string.Equals(sku, p.CodigoSku, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("O SKU deve corresponder ao código do produto.");
        if (produtos.ContainsKey(sku))
        {
            throw new Exception("Erro! Elemento já existe dentro do catalogo.");
        }
        else
        {
            produtos.Add(sku, p);
            avl.Inserir(p);
            categorias.Inserir(p);
            if (registrar)
                log.Registrar($"Produto cadastrado: {sku}");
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
            categorias = new ArvoreCategorias();
            foreach (Produto produto in produtos.Values)
                categorias.Inserir(produto);
            log.Registrar($"Produto removido: {sku}");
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
        return produtos.Count;
    }

    public bool ContemChave(string chave)
    {
        return produtos.ContainsKey(chave);
    }

    public Produto[] BuscarPorCategoria(string categoria)
    {
        return categorias.BuscarPorCategoria(categoria);
    }

    public void ListarTodosOsProdutos()
    {
        Console.WriteLine("====================================================================");
        foreach (Produto p in produtos.Values)
            Console.WriteLine(p.ToString() + " ");
        Console.WriteLine("====================================================================");
    }
}
