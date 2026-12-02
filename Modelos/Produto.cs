public class Produto
{
    public string CodigoSku { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Preco { get; set; }
    public int PesoEmGramas { get; set; }
    public string Chave => CodigoSku;

    public Produto FromCsv(string linha)
    {
        //implementar depois
    }
    public string ToCsv
    {
        //implementar depois
    }

    public override string ToString()
    {
        return ("${CodigoSku} || {Nome} || {Categoria} || {Preco} || {PesoEmGramas}");
    }

}
