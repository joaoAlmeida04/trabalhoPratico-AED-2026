using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class OrdenacaoMergeSort
{
    public void MergeSort(int[] v, int esq, int dir)
    {
        if (esq < dir)
        {
            int meio = (esq + dir) / 2;
            MergeSort(v, esq, meio);
            MergeSort(v, meio + 1, dir);
            Intercala(v, esq, meio, dir);
        }
    }

    void Intercala(int[] v, int esq, int meio, int dir)
    {
        int n1 = meio - esq + 1;
        int n2 = dir - meio;

        int[] v_esq = new int[n1];
        int[] v_dir = new int[n2];

        for (int i = 0; i < n1; i++)
            v_esq[i] = v[esq + i];
        for (int j = 0; j < n2; j++)
            v_dir[j] = v[meio + 1 + j];

        int cont1 = 0, cont2 = 0;
        int k = esq;

        while (cont1 < n1 && cont2 < n2)
        {
            if (v_esq[cont1] <= v_dir[cont2])
            {
                v[k] = v_esq[cont1];
                cont1++;
            }
            else
            {
                v[k] = v_dir[cont2];
                cont2++;
            }
            k++;
        }

        while (cont1 < n1)
        {
            v[k] = v_esq[cont1];
            cont1++;
            k++;
        }

        while (cont2 < n2)
        {
            v[k] = v_dir[cont2];
            cont2++;
            k++;
        }
    }
}