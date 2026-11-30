using BiltifulCosmetico.Classes;
using BiltifulCosmetico.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


namespace BiltifulCosmetico.UI
{
    internal class ProductionMenu
    {
        public static void Menu()
        {
            // carrega uma vez ao entrar no menu; cada alteração é gravada na hora
            List<Production> ListaProducoes = Production.list;
            List<Product> ListaProdutos = new List<Product>();

            while (true)
            {
                Console.WriteLine("\n=== MATÉRIA-PRIMA ===");
                Console.WriteLine("1 - Cadastrar producao");
                Console.WriteLine("2 - Listar producao");
                Console.WriteLine("3 - Remover producao");
                Console.WriteLine("4 - Localizar producao");
                Console.WriteLine("5 - Produzir");
                Console.WriteLine("6 - Sair");
                Console.Write("Opção: ");

                if (!int.TryParse(Console.ReadLine(), out int opcao))
                {
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                switch (opcao)
                {
                    case 0:
                        return;
                    case 1:
                        Registrar(ListaProducoes);
                        continue; ;
                    case 2:
                        Show(ListaProducoes);
                        continue;
                    case 3:
                        RemoveProduction(ListaProducoes);
                        continue;
                    case 4:
                        LocalizeProduction(ListaProducoes);
                        continue;
                    case 5:
                        Produzir(ListaProducoes, ListaProdutos);
                        continue;
                    case 6:
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }


        public static void Registrar(List<Production> productionlist)
        {
            Console.Write("Digite o codigo de barras do produto a ser produzido: ");
            string n = Console.ReadLine();
            Console.Write("Digite a quantidade a ser produzida: ");
            if(float.TryParse(Console.ReadLine(), out float qtd))
                {
                try
                {
                    Production producao = new(n, qtd);
                    producao.Register(producao);
                    Console.WriteLine("Produto cadastrado com sucesso");
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Digite um valor valido (entre 1 e 999,99)");
                }

                Console.Write("Digite a quantidade produzida: ");

                if (!float.TryParse(Console.ReadLine(), out float quantity))
                {
                    Console.WriteLine("Digite uma quantidade válida.");
                    return;
                }

                Production producao = new Production(product.Barcode, quantity);

                producao.Register(producao);

                productionlist.Add(producao);

                Console.WriteLine("Produção cadastrada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
        public static void Show(List<Production> Lista)
        {
            if(Lista == null)
            {
                Console.WriteLine("A lista esta vazia");
            }
            foreach(Production item in Lista)
            {
                Console.WriteLine("===================================");
                Console.WriteLine(item.ToString());
            }
            Console.WriteLine("===================================");
        }

        public static void RemoveProduction(List<Production> productionlist)
        {
            Show(Production.list);
            Console.Write("Digite o id da produção que você deseja remover: ");
            if(int.TryParse(Console.ReadLine(), out int op))
            {
                if (Production.Delete(op))
                {
                    Console.WriteLine("Produto removido com sucesso.");
                }
                else
                {
                    Console.WriteLine("Produto não encontrado");
                }
            }
            else
            {
                Console.WriteLine("Digite um valor valido.");
            }
        }
        public static void LocalizeProduction(List<Production> productionlist)
        {
            Console.Write("Digite o ID do produto que você deseja localizar: ");
            if(int.TryParse(Console.ReadLine(), out int id))
            {
                Production prod = Production.list.Find(p => p.Id == id);
                if(prod != null)
                {
                    Console.WriteLine("Produto encontrado: " + prod.ToString());
                }
                else
                {
                    Console.WriteLine("Item não encontrado");
                }
            }
            else
            {
                Console.WriteLine("Digite um valor válido (numero inteiro)");
            }
        }


        ///Método construido por Inteligência Artificial: ChatGPT.
        public static Product? Produzir(
            List<Production> productionList,
            List<Product> productsList
        )
        {
            Console.Write("Digite o código do produto que deseja colocar em produção: ");
            string? op = Console.ReadLine()?.Trim();

            // Localiza a produção pelo código do produto
            Production? production = productionList.Find(
                p => p.Product == op
            );

            if (production == null)
            {
                Console.WriteLine("Produção não encontrada.");
                return null;
            }

            // Verifica se o produto já foi cadastrado
            if (productsList.Any(p => p.Barcode == production.Product))
            {
                Console.WriteLine("Este produto já foi produzido e cadastrado.");
                return null;
            }

            // Recupera os itens de matéria-prima necessários para esta produção
            List<ProductionItem> productionItems =
                ProductionItemFile.FindByProductionId(production.Id);

            if (productionItems.Count == 0)
            {
                Console.WriteLine("Não existem matérias-primas cadastradas para esta produção.");
                return null;
            }

            // Recupera todos os itens de compras
            PurchaseItemFile purchaseFile = new();

            List<PurchaseItem> purchaseItems = new();

            if (purchaseFile.FileValidation())
            {
                string filePath = Path.Combine(
                    purchaseFile.path,
                    purchaseFile.file
                );

                foreach (string line in File.ReadLines(filePath))
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    int id = int.Parse(line.Substring(0, 5));

                    DateTime date = DateTime.ParseExact(
                        line.Substring(5, 8),
                        "ddMMyyyy",
                        CultureInfo.InvariantCulture
                    );

                    string materialId = line.Substring(13, 6);

                    decimal quantity =
                        decimal.Parse(line.Substring(19, 5)) / 100m;

                    decimal unitValue =
                        decimal.Parse(line.Substring(24, 5)) / 100m;

                    PurchaseItem item = new(
                        id,
                        date,
                        materialId,
                        quantity,
                        unitValue
                    );

                    purchaseItems.Add(item);
                }
            }

            // Identifica as produções anteriores que já foram concluídas.
            // Consideramos concluída a produção cujo produto já está em productsList.
            var completedProductions = productionList.Where(p =>
                p.Id != production.Id &&
                productsList.Any(product => product.Barcode == p.Product)
            );

            // Calcula quanto de cada matéria-prima já foi utilizado
            Dictionary<string, decimal> consumedMaterials = new();

            foreach (var previousProduction in completedProductions)
            {
                List<ProductionItem> previousItems =
                    ProductionItemFile.FindByProductionId(previousProduction.Id);

                foreach (var item in previousItems)
                {
                    string materialId = item.RawMaterial.Id;

                    if (!consumedMaterials.ContainsKey(materialId))
                        consumedMaterials[materialId] = 0;

                    consumedMaterials[materialId] += item.RawMaterialQuantity;
                }
            }

            // Agrupa as matérias-primas necessárias para a produção atual
            var requiredMaterials = productionItems
                .GroupBy(item => item.RawMaterial.Id);

            bool sufficientStock = true;

            foreach (var group in requiredMaterials)
            {
                string materialId = group.Key;
                string materialName = group.First().RawMaterial.Name;

                // Quantidade necessária para o lote atual
                decimal requiredQuantity = group.Sum(
                    item => (decimal)item.RawMaterialQuantity
                );

                // Quantidade total comprada
                decimal purchasedQuantity = purchaseItems
                    .Where(item => item.RawMaterialId == materialId)
                    .Sum(item => item.Quantity);

                // Quantidade já consumida em produções anteriores
                decimal consumedQuantity =
                    consumedMaterials.GetValueOrDefault(materialId, 0);

                // Estoque disponível
                decimal availableQuantity =
                    purchasedQuantity - consumedQuantity;

                if (availableQuantity < requiredQuantity)
                {
                    sufficientStock = false;

                    Console.WriteLine(
                        $"Matéria-prima insuficiente: {materialName}"
                    );

                    Console.WriteLine(
                        $"Necessário: {requiredQuantity} | Disponível: {availableQuantity}"
                    );
                }
            }

            // Cancela a produção caso falte alguma matéria-prima
            if (!sufficientStock)
            {
                Console.WriteLine("Produção cancelada por falta de matéria-prima.");
                return null;
            }

            // Solicita os dados do produto
            Console.Write("Digite o nome do produto: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Digite o preço do produto: ");

            if (!decimal.TryParse(
                Console.ReadLine(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price))
            {
                Console.WriteLine("Preço inválido.");
                return null;
            }

            try
            {
                Product newProduct = new Product(productsList);

                Console.WriteLine("Produto produzido com sucesso!");

                return newProduct;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
