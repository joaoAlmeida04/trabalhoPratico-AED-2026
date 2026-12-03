class Pacote
{
    public Pedido Pedido { get; set; } = new Pedido();
    public string Codigo
    {
        get { return Pedido.Codigo; }
        set { Pedido.Codigo = value; }
    }
    public string Endereco { get; set; } = "";

    public override string ToString()
    {
        return $"{Codigo} | {Pedido.NomeCliente} | {Endereco} | {Pedido.Quantidade} x {Pedido.Produto.Nome} | {Pedido.PesoTotal()} g | R$ {Pedido.ValorTotal():F2}";
    }
}
