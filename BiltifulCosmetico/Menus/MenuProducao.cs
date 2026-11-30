using Biltiful.ConsoleApp.Models;
using BiltifulCosmetico.Classes;
using BiltifulCosmetico.UI;

namespace Biltiful.ConsoleApp.Menus;

// Acesso: ADMIN e PRODUCAO (a checagem já é feita no MenuPrincipal).
// - Produção: manipula
// - Matéria-prima: manipula
// - Fornecedores: PRODUCAO só consulta; ADMIN manipula
public class MenuProducao
{
    public void Exibir(Usuario usuario)
    {

        while (true)
        {
            MenuHelper.Cabecalho("PRODUÇÃO", usuario);
            Console.WriteLine("1 - Produção");
            Console.WriteLine("2 - Matéria-prima");
            Console.WriteLine("3 - Fornecedores (somente consulta)");
            Console.WriteLine("0 - Voltar");

            switch (MenuHelper.LerOpcao())
            {
                case "1":
                    // TODO: trocar pela chamada do menu de Produção (ex.: ProducaoMenu.Menu())
                    ProductionMenu.Menu();
                    break;
                case "2":
                    RawMaterialMenu.MaterialMenu();
                    break;
                case "3":
                        new SupplierConsultaMenu().Exibir();
                    break;
                case "0":
                    return;
                default:
                    MenuHelper.Pausar("Opção inválida.");
                    break;
            }
        }
    }
    public void Producao()
    {
        Console.Write("Digite o ID da produção que você deseja executar: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Production producao = Production.Localize(id);
            if (producao != null)
            {
                Product p;

            }
            else
            {

            }
        }
        else
        {
            throw new InvalidDataException("Digite um valor válido");
        }
    }
}
