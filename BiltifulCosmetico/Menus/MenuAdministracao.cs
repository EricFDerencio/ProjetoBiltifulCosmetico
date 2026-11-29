using Biltiful.ConsoleApp.Models;
using BiltifulCosmetico.Classes;

namespace Biltiful.ConsoleApp.Menus;

// Acesso: somente ADMIN (a checagem já é feita no MenuPrincipal).
// Reúne os cadastros básicos, todos com acesso completo.
public class MenuAdministracao
{
    public void Exibir(Usuario usuario)
    {
        SupplierMenu fornecedores = new SupplierMenu();

        while (true)
        {
            MenuHelper.Cabecalho("ADMINISTRAÇÃO", usuario);
            Console.WriteLine("1 - Clientes (inclui lista de risco)");
            Console.WriteLine("2 - Fornecedores (inclui bloqueados)");
            Console.WriteLine("3 - Matéria-prima");
            Console.WriteLine("4 - Produtos");
            Console.WriteLine("0 - Voltar");

            switch (MenuHelper.LerOpcao())
            {
                case "1":
                    Customer.MenuCliente();
                    break;
                case "2":
                    fornecedores.Menu();
                    break;
                case "3":
                    RawMaterialMenu.MaterialMenu();
                    break;
                case "4":
                    // TODO: trocar pela chamada do menu de Produto (ex.: ProductMenu.Menu())
                    MenuHelper.EmDesenvolvimento("Produtos");
                    break;
                case "0":
                    return;
                default:
                    MenuHelper.Pausar("Opção inválida.");
                    break;
            }
        }
    }
}
