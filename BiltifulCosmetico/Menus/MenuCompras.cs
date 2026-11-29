using Biltiful.ConsoleApp.Models;

namespace Biltiful.ConsoleApp.Menus;

// Acesso: ADMIN e COMPRAS (a checagem já é feita no MenuPrincipal).
// - Compras: manipula
// - Fornecedores: COMPRAS só consulta; ADMIN manipula
// - Matéria-prima: manipula
public class MenuCompras
{
    public void Exibir(Usuario usuario)
    {

        while (true)
        {
            MenuHelper.Cabecalho("COMPRAS", usuario);
            Console.WriteLine("1 - Compras");
            Console.WriteLine("2 - Fornecedores (somente consulta)");
            Console.WriteLine("3 - Matéria-prima");
            Console.WriteLine("0 - Voltar");

            switch (MenuHelper.LerOpcao())
            {
                case "1":
                    SaleMenu.Show();
                    break;
                case "2":
                        new SupplierConsultaMenu().Exibir();
                    break;
                case "3":
                    RawMaterialMenu.MaterialMenu();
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
