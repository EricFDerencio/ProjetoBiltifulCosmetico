using Biltiful.ConsoleApp.Models;

namespace Biltiful.ConsoleApp.Menus;

// Métodos de apoio usados pelos menus dos módulos.
public static class MenuHelper
{
    // ADMIN manipula tudo; nos demais perfis alguns itens ficam só para consulta.
    // Convert.ToString funciona tanto se Perfil for string quanto enum.
    public static bool EhAdmin(Usuario usuario)
    {
        return string.Equals(
            Convert.ToString(usuario.Perfil),
            "ADMIN",
            StringComparison.OrdinalIgnoreCase);
    }

    public static void Cabecalho(string titulo, Usuario usuario)
    {
        Console.Clear();
        Console.WriteLine($"=== BILTIFUL - {titulo} ===");
        Console.WriteLine($"Usuário: {usuario.Nome} | Perfil: {usuario.Perfil}\n");
    }

    public static string LerOpcao()
    {
        Console.Write("Opção: ");
        return Console.ReadLine()?.Trim() ?? "";
    }

    public static void Pausar(string texto)
    {
        Console.WriteLine($"\n{texto}\nPressione ENTER para continuar.");
        Console.ReadLine();
    }

    // Usado nos espaços reservados enquanto o menu do colega não é integrado.
    public static void EmDesenvolvimento(string nome)
    {
        Pausar($"{nome}: menu ainda não integrado.");
    }
}