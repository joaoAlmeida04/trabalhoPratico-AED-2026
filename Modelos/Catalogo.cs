using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


public class Catalogo
{
    private Dictionary<string, Produto> produtos;
    private AVL avl = new AVL();
<<<<<<< HEAD
    private ArvoreCategorias arvoreCat = new ArvoreCategorias();
=======
    private ArvoreCategorias categorias = new ArvoreCategorias();
>>>>>>> d7afbe0ce8af1f1e4aecf99529112b80ca624b4b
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
<<<<<<< HEAD
            arvoreCat.Inserir(p);
            log.Registrar("Adicionar Produtos no Catalogo");
=======
            categorias.Inserir(p);
            if (registrar)
                log.Registrar($"Produto cadastrado: {sku}");
>>>>>>> d7afbe0ce8af1f1e4aecf99529112b80ca624b4b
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
<<<<<<< HEAD
            arvoreCat.Remover(pRemovido.Categoria, pRemovido);
            log.Registrar("Remover Produtos do Catalogo");
=======
            categorias = new ArvoreCategorias();
            foreach (Produto produto in produtos.Values)
                categorias.Inserir(produto);
            log.Registrar($"Produto removido: {sku}");
>>>>>>> d7afbe0ce8af1f1e4aecf99529112b80ca624b4b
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
