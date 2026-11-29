using Biltiful.ConsoleApp.Models;
using BiltifulCosmetico.Classes;

namespace Biltiful.ConsoleApp.Menus;

// Acesso: ADMIN e VENDAS (a checagem já é feita no MenuPrincipal).
// - Vendas: manipula
// - Clientes: manipula
// - Produtos: VENDAS só consulta; ADMIN manipula
public class MenuVendas
{
    public void Exibir(Usuario usuario)
    {
        while (true)
        {
            MenuHelper.Cabecalho("VENDAS", usuario);
            Console.WriteLine("1 - Vendas");
            Console.WriteLine("2 - Clientes");
            Console.WriteLine("3 - Produtos (somente consulta)");
            Console.WriteLine("0 - Voltar");

            switch (MenuHelper.LerOpcao())
            {
                case "1":
                    MenuHelper.EmDesenvolvimento("Vendas");
                    break;
                case "2":
                    Customer.MenuCliente();
                    break;
                case "3":
                        MenuHelper.EmDesenvolvimento("Produtos (somente consulta)");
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
