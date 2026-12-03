class Program
{
    static Dictionary<string, Produto> produtos = new Dictionary<string, Produto>(StringComparer.OrdinalIgnoreCase);

    static void Main()
    {
        if (!CarregarProdutos())
            return;

        Console.WriteLine("Sistema de Logística e Gestão de Entregas");
        Console.WriteLine($"{produtos.Count} produtos carregados.");

        while (true)
        {
            Console.WriteLine("1. Gerenciar estoque");
            Console.WriteLine("2. Montar rotas");
            Console.WriteLine("3. Processar fila de despacho");
            Console.WriteLine("4. Consultar histórico");
            Console.WriteLine("0. Sair");
            Console.Write("Opção: ");
            switch (Console.ReadLine())
            {
                case "1":
                    BuscarProduto();
                    break;
                case "2":
                    MenuRotas.Abrir(produtos);
                    break;
                case "3":
                case "4":
                    Console.WriteLine("Opção em desenvolvimento.");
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

    static bool CarregarProdutos()
    {
        string caminho = Path.Combine(AppContext.BaseDirectory, "produtos_catalogo.csv");
        string[] linhas;
        try
        {
            linhas = File.ReadAllLines(caminho);
        }
        catch (IOException)
        {
            Console.WriteLine("Não foi possível ler produtos_catalogo.csv.");
            return false;
        }

        if (linhas.Length == 0 || linhas[0].Trim() != "SKU;Nome;Categoria;Preco;PesoGramas")
        {
            Console.WriteLine("Cabeçalho do catálogo inválido.");
            return false;
        }

        for (int i = 1; i < linhas.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(linhas[i]))
                continue;

            string[] campos = linhas[i].Split(';');
            for (int j = 0; j < campos.Length; j++)
                campos[j] = campos[j].Trim();

            if (campos.Length != 5 || campos[0] == "" || campos[1] == "" || campos[2] == "")
            {
                Console.WriteLine($"Dados incompletos na linha {i + 1}.");
                return false;
            }

            if (produtos.ContainsKey(campos[0]))
            {
                Console.WriteLine($"SKU repetido: {campos[0]}.");
                return false;
            }

            decimal preco = LerPreco(campos[3]);
            if (preco < 0 || !int.TryParse(campos[4], out int peso) || peso < 0)
            {
                Console.WriteLine($"Preço ou peso inválido na linha {i + 1}.");
                return false;
            }

            Produto produto = new Produto();
            produto.CodigoSku = campos[0];
            produto.Nome = campos[1];
            produto.Categoria = campos[2];
            produto.Preco = preco;
            produto.PesoEmGramas = peso;
            produtos.Add(produto.CodigoSku, produto);
        }

        return true;
    }

    static decimal LerPreco(string texto)
    {
        string[] partes = texto.Split('.');
        if (!long.TryParse(partes[0], out long reais) || reais < 0)
            return -1;

        if (partes.Length == 1)
            return reais;

        if (partes.Length != 2 || partes[1].Length < 1 || partes[1].Length > 2)
            return -1;

        string fracao = partes[1];
        if (!char.IsDigit(fracao[0]) || !char.IsDigit(fracao[fracao.Length - 1]))
            return -1;

        int centavos = int.Parse(fracao);
        if (partes[1].Length == 1)
            centavos *= 10;

        return reais + centavos / 100m;
    }

    static void BuscarProduto()
    {
        Console.Write("Digite o SKU do produto: ");
        string? codigo = Console.ReadLine();
        if (codigo == null)
            return;

        codigo = codigo.Trim();
        if (!produtos.ContainsKey(codigo))
        {
            Console.WriteLine("Produto não encontrado.");
            return;
        }

        Produto produto = produtos[codigo];
        Console.WriteLine($"SKU: {produto.CodigoSku}");
        Console.WriteLine($"Nome: {produto.Nome}");
        Console.WriteLine($"Categoria: {produto.Categoria}");
        Console.WriteLine("Preço: R$ " + produto.Preco.ToString("F2").Replace('.', ','));
        Console.WriteLine($"Peso: {produto.PesoEmGramas} g");
    }
}
