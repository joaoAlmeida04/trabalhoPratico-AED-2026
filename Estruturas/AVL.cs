using System;
using System.Collections.Generic;

class No
{
    public Produto elemento;
    public No? esq, dir;
    public int nivel;

    public No(Produto elemento)
    {
        this.elemento = elemento;
        this.esq = null;
        this.dir = null;
        nivel = 1;
    }

    public No(Produto elemento, No? esq, No? dir, int nivel)
    {
        this.elemento = elemento;
        this.esq = esq;
        this.dir = dir;
        this.nivel = nivel;
    }

    public void SetNivel()
    {
        this.nivel = 1 + Math.Max(GetNivel(esq), GetNivel(dir));
    }

    public static int GetNivel(No? no)
    {
        return (no == null) ? 0 : no.nivel;
    }
}

class AVL
{
    public No? raiz;

    public AVL()
    {
        raiz = null;
    }

    public Produto? Pesquisar(Produto x)
    {
        return ContemProduto(raiz, x) ? x : null;
    }

    private bool ContemProduto(No? i, Produto x)
    {
        if (i == null) return false;
        if (ReferenceEquals(i.elemento, x)) return true;

        if (x.Preco < i.elemento.Preco)
            return ContemProduto(i.esq, x);
        if (x.Preco > i.elemento.Preco)
            return ContemProduto(i.dir, x);

        return ContemProduto(i.esq, x) || ContemProduto(i.dir, x);
    }

    public void Inserir(Produto x)
    {
        raiz = Inserir(x, raiz);
    }

    private No Inserir(Produto x, No? i)
    {
        if (i == null)
        {
            i = new No(x);
        }
        else if (x.Preco < i.elemento.Preco)
        {
            i.esq = Inserir(x, i.esq);
        }
        else
        {
            i.dir = Inserir(x, i.dir);
        }

        return Balancear(i);
    }

    public void Remover(Produto x)
    {
        raiz = Remover(x, raiz);
    }

    private No? Remover(Produto x, No? i)
    {
        if (i == null)
        {
            throw new Exception("Erro ao remover: Produto não encontrado!");
        }

        if (x.Preco < i.elemento.Preco)
        {
            i.esq = Remover(x, i.esq);
        }
        else if (x.Preco > i.elemento.Preco)
        {
            i.dir = Remover(x, i.dir);
        }
        else if (!ReferenceEquals(i.elemento, x))
        {
            if (ContemProduto(i.esq, x))
                i.esq = Remover(x, i.esq);
            else
                i.dir = Remover(x, i.dir);
        }
        else if (i.dir == null)
        {
            return i.esq;
        }
        else if (i.esq == null)
        {
            return i.dir;
        }
        else
        {
            i.esq = MaiorEsq(i, i.esq);
        }

        return Balancear(i);
    }

    public void CaminharCentral()
    {
        Console.WriteLine("[ ");
        CaminharCentral(raiz);
        Console.WriteLine("]");
    }

    public void CaminharCentral(No? i)
    {
        if (i != null)
        {
            CaminharCentral(i.esq);
            Console.Write(i.elemento + " ");
            CaminharCentral(i.dir);
        }
    }

    public void CaminharPre()
    {
        Console.WriteLine("[ ");
        CaminharPre(raiz);
        Console.WriteLine("]");
    }

    public void CaminharPre(No? i)
    {
        if (i != null)
        {
            Console.Write(i.elemento + "(fator " + (No.GetNivel(i.dir) -
            No.GetNivel(i.esq)) + ") ");
            CaminharPre(i.esq);
            CaminharPre(i.dir);
        }
    }

    public void CaminharPos()
    {
        Console.WriteLine("[ ");
        CaminharPos(raiz);
        Console.WriteLine("]");
    }

    public void CaminharPos(No? i)
    {
        if (i != null)
        {
            CaminharPos(i.esq);
            CaminharPos(i.dir);
            Console.Write(i.elemento + " ");
        }
    }

    public No? MaiorEsq(No i, No j)
    {
        if (j.dir == null)
        {
            i.elemento = j.elemento;
            return j.esq;
        }
        j.dir = MaiorEsq(i, j.dir);
        return Balancear(j);
    }

    public No Balancear(No no)
    {
        int fator = No.GetNivel(no.dir) - No.GetNivel(no.esq);

        if (Math.Abs(fator) <= 1)
        {
            no.SetNivel();
        }
        else if (fator == 2)
        {
            No direita = no.dir!;
            int fatorFilhoDir = No.GetNivel(direita.dir) - No.GetNivel(direita.esq);
            if (fatorFilhoDir == -1)
                no.dir = RotacionarDir(direita);
            no = RotacionarEsq(no);
        }
        else if (fator == -2)
        {
            No esquerda = no.esq!;
            int fatorFilhoEsq = No.GetNivel(esquerda.dir) - No.GetNivel(esquerda.esq);
            if (fatorFilhoEsq == 1)
                no.esq = RotacionarEsq(esquerda);
            no = RotacionarDir(no);
        }
        else
        {
            throw new Exception("Erro no nó " + no.elemento + ": fator de balanceamento inválido (" + fator + ").");
        }

        return no;
    }

    public No RotacionarDir(No no)
    {
        No noEsq = no.esq!;
        No? noEsqDir = noEsq.dir;
        noEsq.dir = no;
        no.esq = noEsqDir;
        no.SetNivel();
        noEsq.SetNivel();
        return noEsq;
    }

    public No RotacionarEsq(No no)
    {
        No noDir = no.dir!;
        No? noDirEsq = noDir.esq;
        noDir.esq = no;
        no.dir = noDirEsq;
        no.SetNivel();
        noDir.SetNivel();
        return noDir;
    }

    public List<Produto> BuscarPorFaixaDePreco(decimal precoMinimo, decimal precoMaximo)
    {
        List<Produto> resultado = new List<Produto>();
        BuscarPorFaixaDePreco(raiz, precoMinimo, precoMaximo, resultado);
        return resultado;
    }

    private void BuscarPorFaixaDePreco(No? no, decimal precoMinimo, decimal precoMaximo, List<Produto> resultado)
    {
        if (no == null)
            return;

        if (no.elemento.Preco >= precoMinimo)
            BuscarPorFaixaDePreco(no.esq, precoMinimo, precoMaximo, resultado);

        if (no.elemento.Preco >= precoMinimo && no.elemento.Preco <= precoMaximo)
            resultado.Add(no.elemento);

        if (no.elemento.Preco <= precoMaximo)
            BuscarPorFaixaDePreco(no.dir, precoMinimo, precoMaximo, resultado);
    }
}