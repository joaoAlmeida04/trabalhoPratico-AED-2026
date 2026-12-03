class MenuRotas
{
    private static RotaEntrega[] rotas = new RotaEntrega[0];

    public static void Abrir(Dictionary<string, Produto> catalogo)
    {
        Console.Write("Nome do entregador (abre ou cria a rota): ");
        string nome = LerTexto();
        if (nome == "")
            return;

        RotaEntrega rota = ObterRota(nome);
        while (true)
        {
            Console.WriteLine($"\nRota de {rota.NomeEntregador} | Local atual: {rota.EnderecoAtual}");
            Console.WriteLine("1. Inserir pacote no início");
            Console.WriteLine("2. Inserir pacote no fim");
            Console.WriteLine("3. Remover pacote");
            Console.WriteLine("4. Buscar pacote");
            Console.WriteLine("5. Mover pacote para cima");
            Console.WriteLine("6. Mover pacote para baixo");
            Console.WriteLine("7. Mostrar ordem de entrega");
            Console.WriteLine("8. Registrar quadra percorrida");
            Console.WriteLine("9. Desfazer última quadra");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");
            string? opcao = Console.ReadLine();
            switch (opcao)
            {
                case "1":
                case "2":
                    InserirPacote(rota, catalogo, opcao == "1");
                    break;
                case "3":
                    if (rota.Pacotes.Remover(LerCodigo()))
                        Console.WriteLine("Pacote removido.");
                    else
                        Console.WriteLine("Pacote não encontrado.");
                    break;
                case "4":
                    Pacote? encontrado = rota.Pacotes.Buscar(LerCodigo());
                    if (encontrado == null)
                        Console.WriteLine("Pacote não encontrado.");
                    else
                        Console.WriteLine(encontrado);
                    break;
                case "5":
                    if (!rota.Pacotes.MoverParaCima(LerCodigo()))
                        Console.WriteLine("Pacote não encontrado ou já está no início.");
                    else
                        Console.WriteLine("Pacote subiu uma posição.");
                    break;
                case "6":
                    if (!rota.Pacotes.MoverParaBaixo(LerCodigo()))
                        Console.WriteLine("Pacote não encontrado ou já está no fim.");
                    else
                        Console.WriteLine("Pacote desceu uma posição.");
                    break;
                case "7":
                    rota.Pacotes.Mostrar();
                    break;
                case "8":
                    Console.Write("Endereço de chegada: ");
                    string destino = LerTexto();
                    if (destino != "")
                        rota.PercorrerQuadra(destino);
                    else
                        Console.WriteLine("Informe um endereço.");
                    break;
                case "9":
                    if (!rota.DesfazerUltimaQuadra())
                        Console.WriteLine("Nenhuma quadra para desfazer.");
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

    private static RotaEntrega ObterRota(string nome)
    {
        foreach (RotaEntrega rota in rotas)
        {
            if (string.Equals(rota.NomeEntregador, nome, StringComparison.OrdinalIgnoreCase))
                return rota;
        }

        RotaEntrega nova = new RotaEntrega();
        nova.NomeEntregador = nome;
        Array.Resize(ref rotas, rotas.Length + 1);
        rotas[rotas.Length - 1] = nova;
        return nova;
    }

    private static string LerTexto()
    {
        return (Console.ReadLine() ?? "").Trim();
    }

    private static string LerCodigo()
    {
        Console.Write("Código do pacote: ");
        return LerTexto();
    }

    private static void InserirPacote(RotaEntrega rota, Dictionary<string, Produto> catalogo, bool noInicio)
    {
        string codigo = LerCodigo();
        if (codigo == "" || rota.Pacotes.Buscar(codigo) != null)
        {
            Console.WriteLine("Informe um código que ainda não esteja nesta rota.");
            return;
        }

        Console.Write("SKU do produto: ");
        string sku = LerTexto();
        if (!catalogo.TryGetValue(sku, out Produto? produto))
        {
            Console.WriteLine("Produto não encontrado no catálogo.");
            return;
        }

        Console.Write("Quantidade: ");
        if (!int.TryParse(LerTexto(), out int quantidade) || quantidade <= 0)
        {
            Console.WriteLine("Quantidade inválida.");
            return;
        }

        Console.Write("Nome do cliente: ");
        string cliente = LerTexto();
        Console.Write("Endereço de entrega: ");
        string endereco = LerTexto();
        if (cliente == "" || endereco == "")
        {
            Console.WriteLine("Informe o cliente e o endereço.");
            return;
        }

        Pacote pacote = new Pacote();
        pacote.Codigo = codigo;
        pacote.Endereco = endereco;
        pacote.Pedido.NomeCliente = cliente;
        pacote.Pedido.Produto = produto;
        pacote.Pedido.Quantidade = quantidade;
        if (noInicio)
            rota.Pacotes.InserirInicio(pacote);
        else
            rota.Pacotes.InserirFim(pacote);
        Console.WriteLine("Pacote inserido na rota.");
    }
}
