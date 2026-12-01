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
            string? opcao = Console.ReadLine();

            if (opcao == null || opcao == "0")
                return;

            if (opcao == "1")
                BuscarProduto();
            else if (opcao == "2" || opcao == "3" || opcao == "4")
                Console.WriteLine("Opção em desenvolvimento.");
            else
                Console.WriteLine("Opção inválida.");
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

            string[] campos = linhas[i].Split(';', StringSplitOptions.TrimEntries);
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

            string[] partesPreco = campos[3].Split('.');
            string centavosTexto = partesPreco.Length == 2 ? partesPreco[1] : "0";
            if (centavosTexto.Length == 1)
                centavosTexto += "0";

            if (partesPreco.Length > 2 || centavosTexto.Length != 2 ||
                !long.TryParse(partesPreco[0], out long reais) || reais < 0 ||
                !char.IsDigit(centavosTexto[0]) || !char.IsDigit(centavosTexto[1]) ||
                !int.TryParse(campos[4], out int peso) || peso < 0)
            {
                Console.WriteLine($"Preço ou peso inválido na linha {i + 1}.");
                return false;
            }

            Produto produto = new Produto();
            produto.CodigoSku = campos[0];
            produto.Nome = campos[1];
            produto.Categoria = campos[2];
            produto.Preco = reais + int.Parse(centavosTexto) / 100m;
            produto.PesoEmGramas = peso;
            produtos.Add(produto.CodigoSku, produto);
        }

        return true;
    }

    static void BuscarProduto()
    {
        Console.Write("Digite o SKU do produto: ");
        string? codigo = Console.ReadLine();
        if (codigo == null)
            return;

        if (!produtos.TryGetValue(codigo.Trim(), out Produto? produto))
        {
            Console.WriteLine("Produto não encontrado.");
            return;
        }

        Console.WriteLine($"SKU: {produto.CodigoSku}");
        Console.WriteLine($"Nome: {produto.Nome}");
        Console.WriteLine($"Categoria: {produto.Categoria}");
        Console.WriteLine("Preço: R$ " + produto.Preco.ToString("F2").Replace('.', ','));
        Console.WriteLine($"Peso: {produto.PesoEmGramas} g");
    }
}
