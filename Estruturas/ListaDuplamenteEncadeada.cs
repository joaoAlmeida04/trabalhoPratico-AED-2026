class CelulaDupla
{
    public Pacote? elemento;
    public CelulaDupla? ant, prox;

    public CelulaDupla(Pacote? elemento = null)
    {
        this.elemento = elemento;
    }
}

class ListaDuplamenteEncadeada
{
    private CelulaDupla primeiro, ultimo;
    private int quantidade;

    public ListaDuplamenteEncadeada()
    {
        primeiro = new CelulaDupla();
        ultimo = primeiro;
    }

    public void InserirInicio(Pacote pacote)
    {
        CelulaDupla nova = new CelulaDupla(pacote);
        nova.ant = primeiro;
        nova.prox = primeiro.prox;
        if (nova.prox == null)
            ultimo = nova;
        else
            nova.prox.ant = nova;
        primeiro.prox = nova;
        quantidade++;
    }

    public void InserirFim(Pacote pacote)
    {
        CelulaDupla nova = new CelulaDupla(pacote);
        nova.ant = ultimo;
        ultimo.prox = nova;
        ultimo = nova;
        quantidade++;
    }

    private CelulaDupla? BuscarCelula(string codigo)
    {
        CelulaDupla? atual = primeiro.prox;
        while (atual != null)
        {
            if (string.Equals(atual.elemento!.Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                return atual;
            atual = atual.prox;
        }
        return null;
    }

    public Pacote? Buscar(string codigo)
    {
        CelulaDupla? atual = BuscarCelula(codigo);
        return atual?.elemento;
    }

    public bool Remover(string codigo)
    {
        CelulaDupla? atual = BuscarCelula(codigo);
        if (atual == null)
            return false;

        CelulaDupla anterior = atual.ant!;
        anterior.prox = atual.prox;
        if (atual.prox == null)
            ultimo = anterior;
        else
            atual.prox.ant = anterior;
        quantidade--;
        return true;
    }

    private void TrocarPacotes(CelulaDupla a, CelulaDupla b)
    {
        Pacote? auxiliar = a.elemento;
        a.elemento = b.elemento;
        b.elemento = auxiliar;
    }

    public bool MoverParaCima(string codigo)
    {
        CelulaDupla? atual = BuscarCelula(codigo);
        if (atual == null || atual.ant == primeiro)
            return false;

        TrocarPacotes(atual, atual.ant!);
        return true;
    }

    public bool MoverParaBaixo(string codigo)
    {
        CelulaDupla? atual = BuscarCelula(codigo);
        if (atual == null || atual.prox == null)
            return false;

        TrocarPacotes(atual, atual.prox);
        return true;
    }

    public void Mostrar()
    {
        if (primeiro == ultimo)
            Console.WriteLine("Rota sem pacotes.");

        CelulaDupla? atual = primeiro.prox;
        while (atual != null)
        {
            Console.WriteLine(atual.elemento);
            atual = atual.prox;
        }
    }

    public Pacote[] CopiarPacotes()
    {
        Pacote[] copia = new Pacote[quantidade];
        CelulaDupla? atual = primeiro.prox;
        int i = 0;
        while (atual != null)
        {
            copia[i++] = atual.elemento!;
            atual = atual.prox;
        }
        return copia;
    }

    public void Navegar()
    {
        CelulaDupla? atual = primeiro.prox;
        if (atual == null)
            Console.WriteLine("Rota sem pacotes.");
        while (atual != null)
        {
            Console.WriteLine($"Parada: {atual.elemento}");
            Console.Write("1. Próxima | 2. Anterior | 0. Voltar: ");
            switch (Console.ReadLine())
            {
                case "1":
                    if (atual.prox != null)
                        atual = atual.prox;
                    else
                        Console.WriteLine("Última parada.");
                    break;
                case "2":
                    if (atual.ant != primeiro)
                        atual = atual.ant;
                    else
                        Console.WriteLine("Primeira parada.");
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
}
