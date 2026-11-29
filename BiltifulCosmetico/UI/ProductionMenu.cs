using BiltifulCosmetico.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace BiltifulCosmetico.UI
{
    internal class ProductionMenu
    {
        public static void Menu()
        {
            // carrega uma vez ao entrar no menu; cada alteração é gravada na hora
            List<Production> ListaProducoes = Production.list;

            while (true)
            {
                Console.WriteLine("\n=== MATÉRIA-PRIMA ===");
                Console.WriteLine("1 - Cadastrar producao");
                Console.WriteLine("2 - Listar producao");
                Console.WriteLine("3 - Remover producao");
                Console.WriteLine("4 - Localizar producao");
                Console.WriteLine("5 - Produzir");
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
                        break;
                    case 2:
                        Show(ListaProducoes);
                        break;
                    case 3:
                        RemoveProduction(ListaProducoes);
                        break;
                    case 4:
                        LocalizeProduction(ListaProducoes);
                        break;
                    case 5:
                        Produzir(ListaProducoes);
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            }
        }


        public static void Registrar(List<Production> productionlist)
        {
            try
            {
                List<Product> products = ProductFile.Load();

                Console.Write("Digite o código de barras do produto: ");
                string barcode = Console.ReadLine()!.Trim();

                Product? product = products.Find(p => p.Barcode == barcode);

                if (product == null)
                {
                    Console.WriteLine("Produto não encontrado.");
                    Console.WriteLine("Vamos cadastrar um novo produto.");

                    product = new Product(products);

                    products.Add(product);

                    ProductFile.Save(products);

                    Console.WriteLine("Produto cadastrado com sucesso!");
                }
                else
                {
                    Console.WriteLine("Produto encontrado!");
                    Console.WriteLine(product);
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

        public static void Produzir(List<Production> productionList)
        {
            Console.Write("Digite o codigo do produto que deseja colocar em produção: ");
            string op = Console.ReadLine();
            Production pr = productionList.Find(p => p.Product == op);
            if(pr != null)
            {
                Product p;
                string BarCode = pr.Product;
                Console.Write("Digite o nome do produto: ");
                string name = Console.ReadLine();
                Console.WriteLine("Digite o preco do produto: ");
                if (float.TryParse(Console.ReadLine(), out float preco))
                {
                    string valor = preco.ToString("F2");
                    preco = float.Parse(valor);
                    DateTime registro = DateTime.Now;
                    DateTime ultimaVenda = DateTime.Now;
                    EStatus a = EStatus.Ativo;
                }
                else
                {
                    Console.WriteLine("Valor invalido");
                }
            }
        }
    }
}
