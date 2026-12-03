class ArvoreCategorias
{
    private NoCategoria? raiz;
    private int quantidadeCategorias;

    public ArvoreCategorias()
    {
        raiz = null;
        quantidadeCategorias = 0;
    }

    public bool EstaVazia()
    {
        return raiz == null;
    }

    public int QuantidadeCategorias()
    {
        return quantidadeCategorias;
    }

    public void Inserir(Produto produto)
    {
        raiz = Inserir(raiz, produto);
    }

    private NoCategoria Inserir(NoCategoria? no, Produto produto)
    {
        if (no == null)
        {
            NoCategoria novo = new NoCategoria(produto.Categoria);
            novo.AdicionarProduto(produto);
            quantidadeCategorias++;
            return novo;
        }

        int comparacao = string.Compare(produto.Categoria, no.Categoria, StringComparison.OrdinalIgnoreCase);

        if (comparacao < 0)
            no.Esquerda = Inserir(no.Esquerda, produto);
        else if (comparacao > 0)
            no.Direita = Inserir(no.Direita, produto);
        else
            no.AdicionarProduto(produto);

        return no;
    }

    public bool ExisteCategoria(string categoria)
    {
        return BuscarNo(categoria) != null;
    }

    public Produto[] BuscarPorCategoria(string categoria)
    {
        NoCategoria? no = BuscarNo(categoria);

        if (no == null)
            return new Produto[0];

        Produto[] resultado = new Produto[no.Quantidade];
        NoProduto? atual = no.Primeiro;
        int i = 0;

        while (atual != null)
        {
            resultado[i] = atual.Produto;
            i++;
            atual = atual.Proximo;
        }

        return resultado;
    }

    private NoCategoria? BuscarNo(string categoria)
    {
        NoCategoria? atual = raiz;

        while (atual != null)
        {
            int comparacao = string.Compare(categoria, atual.Categoria, StringComparison.OrdinalIgnoreCase);

            if (comparacao == 0)
                return atual;
            else if (comparacao < 0)
                atual = atual.Esquerda;
            else
                atual = atual.Direita;
        }

        return null;
    }

    public void MostrarCategorias()
    {
        if (raiz == null)
        {
            Console.WriteLine("Nenhuma categoria cadastrada.");
            return;
        }

        MostrarEmOrdem(raiz);
    }

    private void MostrarEmOrdem(NoCategoria? no)
    {
        if (no == null)
            return;

        MostrarEmOrdem(no.Esquerda);
        Console.WriteLine($"{no.Categoria} ({no.Quantidade} produtos)");
        MostrarEmOrdem(no.Direita);
    }
    public bool Remover(string categoria, Produto produto)
    {
        NoCategoria? no = BuscarNo(categoria);
        if (no == null)
            return false;

        NoProduto? anterior = null;
        NoProduto? atual = no.Primeiro;

        while (atual != null && atual.Produto != produto)
        {
            anterior = atual;
            atual = atual.Proximo;
        }

        if (atual == null)
            return false;

        if (anterior == null)
            no.Primeiro = atual.Proximo;
        else
            anterior.Proximo = atual.Proximo;

        if (atual == no.Ultimo)
            no.Ultimo = anterior;

        no.Quantidade--;

        if (no.Quantidade == 0)
        {
            raiz = RemoverNo(raiz, categoria);
            quantidadeCategorias--;
        }

        return true;
    }

    private NoCategoria? RemoverNo(NoCategoria? no, string categoria)
    {
        if (no == null)
            return null;

        int comparacao = string.Compare(categoria, no.Categoria, StringComparison.OrdinalIgnoreCase);

        if (comparacao < 0)
            no.Esquerda = RemoverNo(no.Esquerda, categoria);
        else if (comparacao > 0)
            no.Direita = RemoverNo(no.Direita, categoria);
        else
        {
            if (no.Esquerda == null)
                return no.Direita;
            if (no.Direita == null)
                return no.Esquerda;

            NoCategoria sucessor = no.Direita;
            while (sucessor.Esquerda != null)
                sucessor = sucessor.Esquerda;

            no.Categoria = sucessor.Categoria;
            no.Primeiro = sucessor.Primeiro;
            no.Ultimo = sucessor.Ultimo;
            no.Quantidade = sucessor.Quantidade;

            no.Direita = RemoverNo(no.Direita, sucessor.Categoria);
        }

        return no;
    }
}
class NoProduto
{
    public Produto Produto;
    public NoProduto? Proximo;

    public NoProduto(Produto produto)
    {
        Produto = produto;
        Proximo = null;
    }
}

class NoCategoria
{
    public string Categoria;
    public NoProduto? Primeiro;
    public NoProduto? Ultimo;
    public int Quantidade;
    public NoCategoria? Esquerda;
    public NoCategoria? Direita;

    public NoCategoria(string categoria)
    {
        Categoria = categoria;
        Primeiro = null;
        Ultimo = null;
        Quantidade = 0;
        Esquerda = null;
        Direita = null;
    }

    public void AdicionarProduto(Produto produto)
    {
        NoProduto novo = new NoProduto(produto);

        if (Primeiro == null)
        {
            Primeiro = novo;
            Ultimo = novo;
        }
        else
        {
            Ultimo!.Proximo = novo;
            Ultimo = novo;
        }

        Quantidade++;
    }
}