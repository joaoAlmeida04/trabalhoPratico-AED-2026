class RotaEntrega
{
    public string NomeEntregador { get; set; } = "";
    public ListaDuplamenteEncadeada Pacotes { get; } = new ListaDuplamenteEncadeada();
}
