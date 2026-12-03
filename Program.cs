class Program
{

    static void Main()
    {
        string caminho = Path.GetFullPath("produtos_catalogo.csv");
        if (!File.Exists(caminho))
            caminho = Path.Combine(AppContext.BaseDirectory, "produtos_catalogo.csv");
        string pastaLog = Path.Combine(Path.GetDirectoryName(caminho)!, "LOG");
        Directory.CreateDirectory(pastaLog);
        LogService log = new LogService(Path.Combine(pastaLog, "log_logistica.txt"));
        try
        {
            Catalogo catalogo = new Catalogo(log);
            if (CarregarProdutos(catalogo, caminho))
                AbrirMenu(catalogo, caminho, log);
        }
        finally
        {
            log.Fechar();
        }
    }

    static void AbrirMenu(Catalogo catalogo, string caminho, LogService log)
    {
        MenuRotas menuRotas = new MenuRotas(catalogo, log);
        Console.WriteLine("Sistema de Logística e Gestão de Entregas");
        Console.WriteLine($"{catalogo.QuantidadeProdutos()} produtos carregados.");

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
                    MenuEstoque.Abrir(catalogo, caminho);
                    break;
                case "2":
                    menuRotas.Abrir();
                    break;
                case "3":
                    menuRotas.ProcessarFila();
                    break;
                case "4":
                    menuRotas.ConsultarHistorico();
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

    static bool CarregarProdutos(Catalogo c, string caminho)
    {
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

            if (c.ContemChave(campos[0]))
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
            c.AdicionarProduto(produto.CodigoSku, produto, false);
        }

        return true;
    }

    public static decimal LerPreco(string texto)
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
}
