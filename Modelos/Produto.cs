public class Produto : IComparable<Produto>
{
    public string CodigoSku { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Preco { get; set; }
    public int PesoEmGramas { get; set; }
    public string Chave => CodigoSku;

    public override string ToString()
    {
        return $"{CodigoSku} | {Nome} | {Categoria} | R$ {Preco:F2} | {PesoEmGramas} g";
    }

    public int CompareTo(Produto? outro)
    {
        if (outro == null) return 1;
        return string.Compare(this.CodigoSku, outro.CodigoSku, StringComparison.OrdinalIgnoreCase);
    }

}
