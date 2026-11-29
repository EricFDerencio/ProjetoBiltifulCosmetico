namespace Biltiful.ConsoleApp.Menus;

// Fornecedores somente para consulta (perfis PRODUCAO e COMPRAS).
// Reaproveita os métodos públicos do SupplierMenu, sem alterar a classe original.
public class SupplierConsultaMenu
{
    private readonly SupplierMenu _supplierMenu = new SupplierMenu();

    public void Exibir()
    {
        while (true)
        {
            Console.WriteLine("""

            =========== Fornecedores (somente consulta) ===========
            1 - Localizar cadastro de Fornecedor.
            2 - Verificar status do Fornecedor (bloq./desbloq.).
            3 - Verificar se o Fornecedor está ativo ou inativo.
            0 - Voltar.
            """);

            Console.WriteLine("Escolha a opção desejada: ");
            if (!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Entrada inválida. Digite um número.");
                continue;
            }

            switch (option)
            {
                case 1:
                    _supplierMenu.FindSupplierMenu();
                    break;
                case 2:
                    _supplierMenu.CheckSupplierStatusMenu();
                    break;
                case 3:
                    _supplierMenu.CheckSituationMenu();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }
}
