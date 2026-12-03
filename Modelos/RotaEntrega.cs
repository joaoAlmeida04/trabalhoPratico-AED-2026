class RotaEntrega
{
    public string NomeEntregador { get; set; } = "";
    public ListaDuplamenteEncadeada Pacotes { get; } = new ListaDuplamenteEncadeada();

    public void AdicionarPacote(Pedido pedido)
    {
        
    }
    public bool RemoverPacote(Pedido pedido)
    {
        return true;
    }
    public Pedido BuscarPacote(int Id)
    {
        return null;
    }

    public bool MoverParacima(Pedido pedido)
    {
        return true;
    }
    public bool MoverParaBaixo(Pedido pedido)
    {
        return true;
    }
}
