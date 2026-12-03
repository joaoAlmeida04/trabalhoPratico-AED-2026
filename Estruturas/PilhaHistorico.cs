class CelulaHistorico
{
    public string endereco;
    public CelulaHistorico? prox;

    public CelulaHistorico(string endereco, CelulaHistorico? prox)
    {
        this.endereco = endereco;
        this.prox = prox;
    }
}

class PilhaHistorico
{
    private const int Limite = 10;
    private CelulaHistorico? topo;
    private int quantidade;

    public void Empilhar(string endereco)
    {
        topo = new CelulaHistorico(endereco, topo);
        if (quantidade < Limite)
        {
            quantidade++;
            return;
        }

        CelulaHistorico atual = topo;
        for (int posicao = 1; posicao < Limite; posicao++)
            atual = atual.prox!;
        atual.prox = null;
    }

    public string? Desempilhar()
    {
        if (topo == null)
            return null;

        string endereco = topo.endereco;
        topo = topo.prox;
        quantidade--;
        return endereco;
    }

    public void Mostrar()
    {
        if (topo == null)
            Console.WriteLine("Nenhuma quadra anterior.");

        CelulaHistorico? atual = topo;
        while (atual != null)
        {
            Console.WriteLine(atual.endereco);
            atual = atual.prox;
        }
    }
}
