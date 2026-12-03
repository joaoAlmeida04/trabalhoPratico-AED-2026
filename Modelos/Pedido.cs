class Pedido
{
    public string Id { get; set; } = "";
    public string nomeCliente { get; set; } = "";
    public Produto produto;
    public int quantidade;

    public decimal ValorTotal()
    {
        return 0;
    }
    public int pesoTotal()
    {
        return 0;
    }
}
