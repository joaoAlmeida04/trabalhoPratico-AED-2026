using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class Insercao
{
    int[] array;
    public Insercao(int tamanho)
    {
        array = new int[tamanho];
        Ordernar();
    }

    public void Ordernar()
    {
        for (int i = 1; i < array.Length; i++)
        {
            int tmp = array[i];
            int j = i - 1;
            while ((j >= 0) && (array[j] > tmp))
            {
                array[j + 1] = array[j];
                j--;
            }
            array[j + 1] = tmp;
        }
    }
}
