class Pedido
{
    public string Codigo { get; set; } = "";
    public string NomeCliente { get; set; } = "";
    public Produto Produto { get; set; } = new Produto();
    public int Quantidade { get; set; }
    public string NomeEntregador { get; set; } = "";
    public bool Despachado { get; set; }

    public decimal ValorTotal()
    {
        return Produto.Preco * Quantidade;
    }

    public long PesoTotal()
    {
        return (long)Produto.PesoEmGramas * Quantidade;
    }
}
