class RotaEntrega
{
    public string NomeEntregador { get; set; } = "";
    public ListaDuplamenteEncadeada Pacotes { get; } = new ListaDuplamenteEncadeada();
    public PilhaHistorico Historico { get; } = new PilhaHistorico();
    public string EnderecoAtual { get; private set; } = "Centro de distribuição";

    public void PercorrerQuadra(string destino)
    {
        Historico.Empilhar(EnderecoAtual);
        EnderecoAtual = destino;
    }

    public bool DesfazerUltimaQuadra()
    {
        string? anterior = Historico.Desempilhar();
        if (anterior == null)
            return false;

        EnderecoAtual = anterior;
        return true;
    }
}
