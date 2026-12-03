using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class LogService
{
    private readonly string caminho;
    private StreamWriter sw;


    public LogService(string caminho)
    {
        this.caminho = caminho;
        sw = new StreamWriter(caminho, true, System.Text.Encoding.UTF8);
    }

    public void Registrar(string acao)
    {
        string linha = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " || " + acao;
        sw.WriteLine($"{linha}");
        sw.Flush();
    }
    public void Fechar()
    {
        sw.Close();
    }
}