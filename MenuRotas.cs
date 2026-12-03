class MenuRotas
{
    private RotaEntrega[] rotas = new RotaEntrega[0];
    private Catalogo catalogo;
    private LogService log;
    private FilaDespacho fila = new FilaDespacho();

    public MenuRotas(Catalogo catalogo, LogService log)
    {
        this.catalogo = catalogo;
        this.log = log;
    }

    public void Abrir()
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
            Console.WriteLine("10. Navegar pelas paradas");
            Console.WriteLine("11. Confirmar entrega de pacote");
            Console.WriteLine("0. Voltar");
            Console.Write("Opção: ");
            string? opcao = Console.ReadLine();
            switch (opcao)
            {
                case "1":
                case "2":
                    InserirPacote(rota, opcao == "1");
                    break;
                case "3":
                    RemoverPacote(rota);
                    break;
                case "4":
                    Pacote? encontrado = rota.Pacotes.Buscar(LerCodigo());
                    if (encontrado == null)
                        Console.WriteLine("Pacote não encontrado.");
                    else
                        Console.WriteLine(encontrado);
                    break;
                case "5":
                case "6":
                    MoverPacote(rota, opcao == "5");
                    break;
                case "7":
                    MostrarRota(rota);
                    break;
                case "8":
                    Console.Write("Endereço de chegada: ");
                    string destino = LerTexto();
                    if (destino != "")
                    {
                        rota.PercorrerQuadra(destino);
                        log.Registrar($"Quadra percorrida por {nome}: {destino}");
                    }
                    else
                        Console.WriteLine("Informe um endereço.");
                    break;
                case "9":
                    if (!rota.DesfazerUltimaQuadra())
                        Console.WriteLine("Nenhuma quadra para desfazer.");
                    else
                        log.Registrar($"Retorno de {nome} para {rota.EnderecoAtual}");
                    break;
                case "10":
                    rota.Pacotes.Navegar();
                    break;
                case "11":
                    ConfirmarEntrega(rota);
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

    private RotaEntrega? BuscarRota(string nome)
    {
        foreach (RotaEntrega rota in rotas)
        {
            if (string.Equals(rota.NomeEntregador, nome, StringComparison.OrdinalIgnoreCase))
                return rota;
        }
        return null;
    }

    private RotaEntrega ObterRota(string nome)
    {
        RotaEntrega? existente = BuscarRota(nome);
        if (existente != null)
            return existente;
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

    private void InserirPacote(RotaEntrega rota, bool noInicio)
    {
        string codigo = LerCodigo();
        if (codigo == "" || rota.Pacotes.Buscar(codigo) != null)
        {
            Console.WriteLine("Informe um código que ainda não esteja nesta rota.");
            return;
        }

        Console.Write("SKU do produto: ");
        string sku = LerTexto();
        if (!catalogo.ContemChave(sku))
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
        pacote.Pedido.Produto = catalogo.BuscarPorSKU(sku);
        pacote.Pedido.Quantidade = quantidade;
        pacote.Pedido.NomeEntregador = rota.NomeEntregador;
        if (noInicio)
            rota.Pacotes.InserirInicio(pacote);
        else
            rota.Pacotes.InserirFim(pacote);
        fila.Enfileirar(pacote.Pedido);
        log.Registrar($"Pacote {codigo} inserido na rota de {rota.NomeEntregador}. Pedido enfileirado.");
        Console.WriteLine("Pacote inserido na rota e pedido enfileirado.");
    }

    private void RemoverPacote(RotaEntrega rota)
    {
        string codigo = LerCodigo();
        Pacote? pacote = rota.Pacotes.Buscar(codigo);
        if (pacote == null)
        {
            Console.WriteLine("Pacote não encontrado.");
            return;
        }
        rota.Pacotes.Remover(codigo);
        fila.Cancelar(pacote.Pedido);
        log.Registrar($"Pacote {codigo} removido da rota de {rota.NomeEntregador}.");
        Console.WriteLine("Pacote removido.");
    }

    private void MoverPacote(RotaEntrega rota, bool paraCima)
    {
        string codigo = LerCodigo();
        bool moveu;
        if (paraCima)
            moveu = rota.Pacotes.MoverParaCima(codigo);
        else
            moveu = rota.Pacotes.MoverParaBaixo(codigo);

        if (moveu)
        {
            log.Registrar($"Prioridade do pacote {codigo} alterada na rota de {rota.NomeEntregador}.");
            Console.WriteLine("Prioridade alterada.");
        }
        else
            Console.WriteLine("Pacote não encontrado ou já está no limite da rota.");
    }

    private static void MostrarRota(RotaEntrega rota)
    {
        Pacote[] pacotes = rota.Pacotes.CopiarPacotes();
        if (pacotes.Length == 0)
        {
            Console.WriteLine("Rota sem pacotes.");
            return;
        }
        int ordem = Program.LerOrdem("Nome do cliente", "Peso total", "Valor total");
        if (ordem != 0)
            Insercao.OrdenarPacotes(pacotes, ordem);
        foreach (Pacote pacote in pacotes)
            Console.WriteLine(pacote);
    }

    private void ConfirmarEntrega(RotaEntrega rota)
    {
        Pacote? pacote = rota.Pacotes.Buscar(LerCodigo());
        if (pacote == null)
        {
            Console.WriteLine("Pacote não encontrado nesta rota.");
            return;
        }
        if (!pacote.Pedido.Despachado)
        {
            Console.WriteLine("O pedido ainda aguarda despacho.");
            return;
        }
        if (!string.Equals(rota.EnderecoAtual, pacote.Endereco, StringComparison.OrdinalIgnoreCase))
            rota.PercorrerQuadra(pacote.Endereco);
        rota.Pacotes.Remover(pacote.Codigo);
        string mensagem = $"Pacote {pacote.Codigo} entregue a {pacote.Pedido.NomeCliente} em {pacote.Endereco} por {rota.NomeEntregador}.";
        log.Registrar(mensagem);
        Console.WriteLine(mensagem);
    }

    public void ProcessarFila()
    {
        while (true)
        {
            fila.Mostrar();
            Console.Write("1. Despachar o primeiro pedido | 2. Receber novo pedido | 0. Voltar: ");
            string? opcao = Console.ReadLine();
            if (opcao == "0" || opcao == null)
                return;
            if (opcao == "2")
            {
                Console.Write("Nome do entregador: ");
                string nome = LerTexto();
                if (nome != "")
                    InserirPacote(ObterRota(nome), false);
            }
            else if (opcao == "1")
            {
                Pedido? pedido = fila.Desenfileirar();
                if (pedido == null)
                {
                    Console.WriteLine("Nenhum pedido para despachar.");
                    continue;
                }
                pedido.Despachado = true;
                string mensagem = $"Pedido {pedido.Codigo} despachado para {pedido.NomeEntregador}.";
                log.Registrar(mensagem);
                Console.WriteLine(mensagem);
            }
            else
                Console.WriteLine("Opção inválida.");
        }
    }

    public void ConsultarHistorico()
    {
        Console.Write("Nome do entregador: ");
        RotaEntrega? rota = BuscarRota(LerTexto());
        if (rota == null)
        {
            Console.WriteLine("Rota não encontrada.");
            return;
        }
        Console.WriteLine($"Local atual: {rota.EnderecoAtual}");
        Console.WriteLine("Endereços anteriores (do mais recente ao mais antigo):");
        rota.Historico.Mostrar();
    }
}
