using BiltifulCosmetico.Classes;
using BiltifulCosmetico.Services;

public static class SaleMenu
{
    private static SalesFileManager _fileManager = null!;
    private static SalesManager _manager = null!;
    private static List<Product> _products = new();

    public static void Show()
    {
        // recarrega tudo ao entrar (os outros menus podem ter alterado produtos/clientes)
        if (!Load())
            return;

        while (true)
        {
            Console.WriteLine("\n=== VENDAS ===");
            Console.WriteLine("1 - Cadastrar venda");
            Console.WriteLine("2 - Localizar venda");
            Console.WriteLine("3 - Excluir venda");
            Console.WriteLine("4 - Navegar pelas vendas");
            Console.WriteLine("5 - Consultar estoque de um produto");
            Console.WriteLine("0 - Voltar");
            Console.Write("Opção: ");

            try
            {
                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        RegisterSale();
                        break;
                    case "2":
                        SearchSale();
                        break;
                    case "3":
                        DeleteSale();
                        break;
                    case "4":
                        NavigateSales();
                        break;
                    case "5":
                        CheckStock();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
            catch (Exception ex) when (IsExpected(ex))
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    // carrega produtos e vendas; retorna false se algum arquivo estiver inválido
    private static bool Load()
    {
        try
        {
            _products = ProductFile.Load();

            _fileManager = new SalesFileManager(
                new SaleFileRepository(),
                new SaleItemFileRepository());

            _manager = new SalesManager(_products);
            _manager.LoadSales(_fileManager.LoadAll());

            return true;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            Console.WriteLine($"Não foi possível carregar os dados de vendas: {ex.Message}");
            return false;
        }
    }

    private static void RegisterSale()
    {
        // ----- cliente -----
        Console.Write("CPF do cliente: ");
        string cpf;

        try
        {
            cpf = Customer.NormalizarCpf(Console.ReadLine() ?? "");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }

        if (!Customer.ValidarDigitoVerificador(cpf))
        {
            Console.WriteLine("CPF inválido.");
            return;
        }

        string? record = CustomerFile.FindCustomerByCPF(cpf);

        if (record == null)
        {
            Console.WriteLine("Cliente não cadastrado.");
            return;
        }

        Customer customer = new Customer(record);

        // a spec pede nome e data de nascimento para conferência
        Console.WriteLine($"Cliente: {customer.Name}");
        Console.WriteLine($"Data de nascimento: {customer.BirthDate:dd/MM/yyyy}");

        // checagens antecipadas só para não digitar os itens à toa;
        // quem garante a regra de verdade é o SalesManager.RegisterSale
        if (customer.Situation != ESituation.Active)
        {
            Console.WriteLine("Venda bloqueada: cliente inativo.");
            return;
        }

        if (!customer.IsAdult())
        {
            Console.WriteLine("Venda bloqueada: cliente menor de 18 anos.");
            return;
        }

        if (new RiskFileRepository().IsCpfAtRisk(cpf))
        {
            Console.WriteLine("Venda bloqueada: CPF consta na lista de risco.");
            return;
        }

        Console.Write("Confirma o cliente? (S/N): ");
        if (!IsYes(Console.ReadLine()))
        {
            Console.WriteLine("Venda cancelada.");
            return;
        }

        // ----- itens (de 1 a 3) -----
        List<SaleItem> items = new List<SaleItem>();

        while (items.Count < 3)
        {
            SaleItem? item = ReadItem(items);

            if (item != null)
                items.Add(item);

            if (items.Count == 3)
                break;

            Console.Write(items.Count == 0
                ? "Tentar novamente? (S/N): "
                : "Adicionar outro item? (S/N): ");

            if (!IsYes(Console.ReadLine()))
                break;
        }

        if (items.Count == 0)
        {
            Console.WriteLine("Venda cancelada: nenhum item informado.");
            return;
        }

        // ----- resumo e confirmação -----
        Console.WriteLine("\nResumo da venda:");
        foreach (SaleItem item in items)
            PrintItem(item);
        Console.WriteLine($"Total: {items.Sum(i => i.ItemTotal):C}");

        Console.Write("Confirmar venda? (S/N): ");
        if (!IsYes(Console.ReadLine()))
        {
            Console.WriteLine("Venda cancelada.");
            return;
        }

        // ----- registro -----
        Sale sale = new Sale { ClientCPF = cpf, Items = items };

        try
        {
            // valida cliente, risco, produto, ESTOQUE e atualiza a última compra do cliente
            _manager.RegisterSale(sale);
            _fileManager.SaveAll(_manager.GetAllSales());
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            Console.WriteLine($"Venda não registrada: {ex.Message}");
            Load(); // volta a memória ao que está nos arquivos
            return;
        }

        // atualiza a última venda dos produtos vendidos
        foreach (SaleItem item in sale.Items)
        {
            Product? product = _products.FirstOrDefault(p => p.Barcode == item.ProductCode);
            product?.SetCurrentDate();
        }

        try
        {
            ProductFile.Save(_products);
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            Console.WriteLine($"Venda registrada, mas não foi possível atualizar a última venda dos produtos: {ex.Message}");
        }

        Console.WriteLine($"Venda {sale.SaleId:D5} registrada. Total: {sale.TotalAmount:C}");
    }

    // lê e valida um item; retorna null se algo estiver errado
    private static SaleItem? ReadItem(List<SaleItem> itemsInSale)
    {
        Console.Write("Código de barras do produto (13 dígitos): ");
        string code = (Console.ReadLine() ?? "").Trim();

        Product? product = _products.FirstOrDefault(p => p.Barcode == code);

        if (product == null)
        {
            Console.WriteLine("Produto não encontrado.");
            return null;
        }

        if (product.Status != EStatus.Ativo)
        {
            Console.WriteLine("Produto inativo.");
            return null;
        }

        // estoque = produzido - vendido - o que já está neste mesmo carrinho
        int alreadyInSale = itemsInSale
            .Where(i => i.ProductCode == code)
            .Sum(i => i.Quantity);

        decimal available = _manager.GetAvailableStock(code) - alreadyInSale;

        Console.WriteLine($"{product.Name} | Preço: {product.SalePrice:C} | Estoque disponível: {Math.Max(0, available):0.##}");

        if (available < 1)
        {
            Console.WriteLine("Produto sem estoque disponível.");
            return null;
        }

        Console.Write("Quantidade: ");

        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 1 || quantity > 999)
        {
            Console.WriteLine("Quantidade inválida (use um número inteiro de 1 a 999).");
            return null;
        }

        if (quantity > available)
        {
            Console.WriteLine($"Estoque insuficiente. Disponível: {available:0.##}.");
            return null;
        }

        if (quantity * product.SalePrice > 9999.99m)
        {
            Console.WriteLine("O total do item não pode ultrapassar R$ 9.999,99.");
            return null;
        }

        // o preço sempre vem do cadastro do produto
        return new SaleItem
        {
            ProductCode = code,
            Quantity = quantity,
            UnitPrice = product.SalePrice
        };
    }

    private static void SearchSale()
    {
        if (!TryReadSaleId(out int id))
            return;

        Sale? sale = _manager.FindSale(id);

        if (sale == null)
        {
            Console.WriteLine("Venda não encontrada.");
            return;
        }

        PrintSale(sale);
    }

    private static void DeleteSale()
    {
        if (!TryReadSaleId(out int id))
            return;

        if (_manager.FindSale(id) == null)
        {
            Console.WriteLine("Venda não encontrada.");
            return;
        }

        Console.Write($"Excluir a venda {id:D5} e todos os seus itens? (S/N): ");
        if (!IsYes(Console.ReadLine()))
        {
            Console.WriteLine("Exclusão cancelada.");
            return;
        }

        if (_manager.DeleteSale(id, _fileManager))
            Console.WriteLine("Venda excluída. As quantidades voltam ao estoque.");
        else
            Console.WriteLine("Não foi possível excluir a venda.");
    }

    private static void NavigateSales()
    {
        Sale? current = _manager.GetFirstSale();

        if (current == null)
        {
            Console.WriteLine("Nenhuma venda cadastrada.");
            return;
        }

        while (true)
        {
            Console.WriteLine();
            PrintSale(current);
            Console.WriteLine("\n1 - Primeiro | 2 - Anterior | 3 - Próximo | 4 - Último | 0 - Sair");
            Console.Write("Opção: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    current = _manager.GetFirstSale() ?? current;
                    break;
                case "2":
                    Sale? previous = _manager.GetPreviousSale();
                    if (previous == null)
                        Console.WriteLine("Já é a primeira venda.");
                    else
                        current = previous;
                    break;
                case "3":
                    Sale? next = _manager.GetNextSale();
                    if (next == null)
                        Console.WriteLine("Já é a última venda.");
                    else
                        current = next;
                    break;
                case "4":
                    current = _manager.GetLastSale() ?? current;
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    private static void CheckStock()
    {
        Console.Write("Código de barras do produto: ");
        string code = (Console.ReadLine() ?? "").Trim();

        Product? product = _products.FirstOrDefault(p => p.Barcode == code);

        if (product == null)
        {
            Console.WriteLine("Produto não encontrado.");
            return;
        }

        decimal produced = _manager.GetProducedQuantity(code);
        int sold = _manager.GetSoldQuantity(code);

        Console.WriteLine($"{product.Name} ({product.Status})");
        Console.WriteLine($"Produzido: {produced:0.##}");
        Console.WriteLine($"Vendido:   {sold}");
        Console.WriteLine($"Disponível: {produced - sold:0.##}");
    }

    // ----- impressão -----

    private static void PrintSale(Sale sale)
    {
        Console.WriteLine($"Venda: {sale.SaleId:D5}");
        Console.WriteLine($"Data: {sale.SaleDate:dd/MM/yyyy}");
        Console.WriteLine($"Cliente: {sale.ClientCPF} - {FindCustomerName(sale.ClientCPF)}");
        Console.WriteLine("Itens:");

        foreach (SaleItem item in sale.Items)
            PrintItem(item);

        Console.WriteLine($"Total da venda: {sale.TotalAmount:C}");
    }

    private static void PrintItem(SaleItem item)
    {
        string name = _products.FirstOrDefault(p => p.Barcode == item.ProductCode)?.Name
            ?? "(produto não encontrado)";

        Console.WriteLine(
            $"  {item.ProductCode} | {name} | Qtd: {item.Quantity} | Unit.: {item.UnitPrice:C} | Total: {item.ItemTotal:C}");
    }

    private static string FindCustomerName(string cpf)
    {
        try
        {
            string? record = CustomerFile.FindCustomerByCPF(cpf);
            return record == null ? "(cliente não encontrado)" : new Customer(record).Name;
        }
        catch (Exception ex) when (IsExpected(ex))
        {
            return "(cliente indisponível)";
        }
    }

    // ----- apoio -----

    private static bool TryReadSaleId(out int id)
    {
        Console.Write("Código da venda: ");

        if (int.TryParse(Console.ReadLine(), out id) && id >= 1 && id <= 99999)
            return true;

        Console.WriteLine("Código inválido.");
        return false;
    }

    private static bool IsYes(string? answer)
    {
        return answer?.Trim().Equals("S", StringComparison.OrdinalIgnoreCase) == true;
    }

    // erros "normais" (arquivo ruim, dado inválido, regra de negócio) não derrubam o programa
    private static bool IsExpected(Exception ex)
    {
        return ex is IOException
            || ex is InvalidDataException
            || ex is InvalidOperationException
            || ex is ArgumentException
            || ex is FormatException
            || ex is UnauthorizedAccessException;
    }
}
