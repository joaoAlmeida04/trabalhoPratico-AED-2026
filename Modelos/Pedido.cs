class Pedido
{
    public string Codigo { get; set; } = "";
    public string NomeCliente { get; set; } = "";
    public Produto Produto { get; set; } = new Produto();
    public int Quantidade { get; set; }
}
