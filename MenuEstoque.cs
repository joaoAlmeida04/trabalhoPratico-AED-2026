using System.Globalization;

class MenuEstoque
{
    public static void Abrir(Catalogo catalogo, string caminho)
    {
        while (true)
        {
            Console.WriteLine("1. Buscar por SKU");
            Console.WriteLine("2. Buscar por categoria");
            Console.WriteLine("3. Cadastrar produto");
            Console.WriteLine("4. Listar produtos");
            Console.WriteLine("5. Buscar por faixa de preço");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");
            switch (Console.ReadLine())
            {
                case "1":
                    string sku = LerCampo("SKU");
                    if (catalogo.ContemChave(sku))
                        Console.WriteLine(catalogo.BuscarPorSKU(sku));
                    else
                        Console.WriteLine("Produto não encontrado.");
                    break;
                case "2":
                    Produto[] produtos = catalogo.BuscarPorCategoria(LerCampo("Categoria"));
                    if (produtos.Length == 0)
                    {
                        Console.WriteLine("Nenhum produto nesta categoria.");
                        break;
                    }
                    MostrarResultado(produtos);
                    break;
                case "3":
                    Cadastrar(catalogo, caminho);
                    break;
                case "4":
                    catalogo.ListarTodosOsProdutos();
                    break;
                case "5":
                    BuscarPorPreco(catalogo);
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    private static string LerCampo(string nome)
    {
        Console.Write($"{nome}: ");
        return (Console.ReadLine() ?? "").Trim();
    }

    private static void MostrarResultado(Produto[] produtos)
    {
        int ordem = Program.LerOrdem("Nome do produto", "Peso", "Preço");
        if (ordem != 0)
            Insercao.OrdenarProdutos(produtos, ordem);
        foreach (Produto produto in produtos)
            Console.WriteLine(produto.ToString());
    }

    private static void BuscarPorPreco(Catalogo catalogo)
    {
        decimal minimo = Program.LerPreco(LerCampo("Preço mínimo").Replace(',', '.'));
        decimal maximo = Program.LerPreco(LerCampo("Preço máximo").Replace(',', '.'));
        if (minimo < 0 || maximo < minimo)
        {
            Console.WriteLine("Faixa inválida. Informe preços em ordem crescente.");
            return;
        }
        Produto[] produtos = catalogo.BuscarPorFaixaDePreco(minimo, maximo);
        if (produtos.Length == 0)
            Console.WriteLine("Nenhum produto nesta faixa de preço.");
        else
            MostrarResultado(produtos);
    }

    private static void Cadastrar(Catalogo catalogo, string caminho)
    {
        Produto produto = new Produto();
        produto.CodigoSku = LerCampo("SKU");
        if (catalogo.ContemChave(produto.CodigoSku))
        {
            Console.WriteLine("SKU já cadastrado.");
            return;
        }

        produto.Nome = LerCampo("Nome");
        produto.Categoria = LerCampo("Categoria");
        if (!CampoValido(produto.CodigoSku) || !CampoValido(produto.Nome) || !CampoValido(produto.Categoria))
        {
            Console.WriteLine("Preencha SKU, nome e categoria sem ponto e vírgula.");
            return;
        }
        produto.Preco = Program.LerPreco(LerCampo("Preço").Replace(',', '.'));
        if (produto.Preco < 0 || !int.TryParse(LerCampo("Peso em gramas"), out int peso) || peso < 0)
        {
            Console.WriteLine("Preço ou peso inválido.");
            return;
        }
        produto.PesoEmGramas = peso;
        string preco = produto.Preco.ToString("F2", CultureInfo.InvariantCulture);
        string linha = $"{produto.CodigoSku};{produto.Nome};{produto.Categoria};{preco};{peso}";
        try
        {
            File.AppendAllText(caminho, Environment.NewLine + linha);
        }
        catch (IOException)
        {
            Console.WriteLine("Não foi possível gravar o produto no catálogo.");
            return;
        }
        catalogo.AdicionarProduto(produto.CodigoSku, produto);
        Console.WriteLine("Produto cadastrado.");
    }

    private static bool CampoValido(string campo)
    {
        return campo.Length > 0 && !campo.Contains(';');
    }
}
