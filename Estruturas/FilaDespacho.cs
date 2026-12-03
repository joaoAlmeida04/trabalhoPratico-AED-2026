class FilaDespacho
{
    private Pedido?[] pedidos;
    private int inicio;
    private int fim;
    private int quantidade;

    public FilaDespacho()
    {
        pedidos = new Pedido?[10];
        inicio = 0;
        fim = 0;
        quantidade = 0;
    }

    public FilaDespacho(int capacidadeInicial)
    {
        if (capacidadeInicial <= 0)
            capacidadeInicial = 10;

        pedidos = new Pedido?[capacidadeInicial];
        inicio = 0;
        fim = 0;
        quantidade = 0;
    }

    public bool EstaVazia()
    {
        return quantidade == 0;
    }

    public int Quantidade()
    {
        return quantidade;
    }

    public void Enfileirar(Pedido pedido)
    {
        if (quantidade == pedidos.Length)
            AumentarCapacidade();

        pedidos[fim] = pedido;
        fim = (fim + 1) % pedidos.Length;
        quantidade++;
    }

    public Pedido? Desenfileirar()
    {
        if (EstaVazia())
            return null;

        Pedido? pedido = pedidos[inicio];
        pedidos[inicio] = null;
        inicio = (inicio + 1) % pedidos.Length;
        quantidade--;
        return pedido;
    }

    public Pedido? Primeiro()
    {
        if (EstaVazia())
            return null;

        return pedidos[inicio];
    }

    public void Cancelar(Pedido pedido)
    {
        int total = quantidade;
        for (int i = 0; i < total; i++)
        {
            Pedido atual = Desenfileirar()!;
            if (atual != pedido)
                Enfileirar(atual);
        }
    }

    public void Mostrar()
    {
        if (EstaVazia())
        {
            Console.WriteLine("Fila de despacho vazia.");
            return;
        }

        for (int i = 0; i < quantidade; i++)
        {
            Pedido? pedido = pedidos[(inicio + i) % pedidos.Length];
            if (pedido != null)
                Console.WriteLine($"{i + 1}. Pedido {pedido.Codigo} | Cliente: {pedido.NomeCliente}");
        }
    }

    private void AumentarCapacidade()
    {
        Pedido?[] novoVetor = new Pedido?[pedidos.Length * 2];

        for (int i = 0; i < quantidade; i++)
            novoVetor[i] = pedidos[(inicio + i) % pedidos.Length];

        pedidos = novoVetor;
        inicio = 0;
        fim = quantidade;
    }
}
