class Produto
{
    public string CodigoSku { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Preco { get; set; }
    public int PesoEmGramas { get; set; }
    public string Chave => CodigoSku;
}
