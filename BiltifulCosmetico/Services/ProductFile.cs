// Ponto único de acesso ao Produto.dat (nome conforme a spec).
// Reaproveita a leitura e a gravação que já existem em Product.
// O futuro menu de Produto deve usar este mesmo caminho.
public static class ProductFile
{
    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "biltiful",
        "Produto.dat");

    public static List<Product> Load()
    {
        // sem arquivo = nenhum produto cadastrado ainda
        if (!File.Exists(FilePath))
            return new List<Product>();

        return Product.ReadProdcutsFile(FilePath);
    }

    public static void Save(List<Product> products)
    {
        Product.SaveProductsFile(products, FilePath);
    }
}