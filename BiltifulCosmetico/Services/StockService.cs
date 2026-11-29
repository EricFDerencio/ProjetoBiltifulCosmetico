using System.Globalization;
using BiltifulCosmetico.Dados;

// Estoque = quantidade produzida - quantidade vendida.
// Esta classe cuida só da PRODUZIDA (lida do arquivo de produção).
// A VENDIDA é somada pelo SalesManager a partir das vendas já registradas.
public static class StockService
{
    // Layout gravado hoje por Production.Register:
    //   Id (5) | data (10) | produto (20) | quantidade (10)
    // Se o layout do arquivo de produção mudar, este é o único lugar a ajustar.
    private const int ProductStart = 15;
    private const int ProductLength = 20;
    private const int QuantityStart = 35;

    public static decimal GetProducedQuantity(string productBarcode)
    {
        if (string.IsNullOrWhiteSpace(productBarcode))
            return 0m;

        string path = ProductionFiles.caminho;

        // sem arquivo = nada foi produzido ainda
        if (!File.Exists(path))
            return 0m;

        decimal total = 0m;
        int lineNumber = 0;

        foreach (string line in File.ReadLines(path))
        {
            lineNumber++;

            // Production.Register grava "\n" antes do registro, então há linhas em branco
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.Length <= QuantityStart)
            {
                throw new InvalidDataException(
                    $"Registro inválido na linha {lineNumber} do arquivo de produção."
                );
            }

            string barcode = line.Substring(ProductStart, ProductLength).Trim();

            if (barcode != productBarcode)
                continue;

            string quantityText = line.Substring(QuantityStart).Trim();

            // a quantidade é gravada com Quantity.ToString(), ou seja, na cultura atual
            if (!decimal.TryParse(
                    quantityText,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal quantity))
            {
                throw new InvalidDataException(
                    $"Quantidade inválida na linha {lineNumber} do arquivo de produção."
                );
            }

            total += quantity;
        }

        return total;
    }
}
