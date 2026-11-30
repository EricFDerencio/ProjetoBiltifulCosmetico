using System.Xml.Linq;

public class ProductMenu
{
    public int MainMenu()
    {
        int option;
        bool isValid;
        do
        {
            Console.Clear();
            Console.WriteLine($"""
                         Informe uma opção: 
                         1 - Cadastrar
                         2 - Localizar um produto
                         3 - Navegar pelos produtos
                         0 - Voltar
                         """);

            string? input = Console.ReadLine();
            isValid = int.TryParse(input, out option) && option >= 0 && option <= 3;

        } while (!isValid);

        return option;
    }

    public void RegisterProduct(List<Product> listProduct) //método registrar produto
    {
        var newProduct = new Product(listProduct); //cria um novo objeto do tipo produto
        listProduct.Add(newProduct); //adiciona na lista

    }

    public void FindAndShowProduct(List<Product> listProduct) //encontra um único produto
    {
        int indice = 1;
        List<Product> foundProducts = new List<Product>(); //cria uma nova lista de produtos encontrados
        try
        {
            string nameProduct;
            bool isValid = false;

            //recebe o nome para procurar
            do
            {
                Console.WriteLine("Insira o nome do produto para localizar: ");
                nameProduct = Console.ReadLine()!.Trim();

                if (!string.IsNullOrEmpty(nameProduct) && nameProduct.Length <= 20)
                {

                    for (int i = 0; i < nameProduct.Length; i++)
                    {
                        if (!char.IsLetterOrDigit(nameProduct, i))
                        {
                            Console.WriteLine("Nome inválido, só é permitido letras e números!");
                            isValid = false;
                            break;
                        }
                        else
                        {
                            isValid = true;
                        }
                    }

                }

            } while (isValid == false);

            //lê a lista inteira e guarda todos os produtos que contém o nome digitado.
            foreach (var item in listProduct)
            {
                if (item.Name.Contains(nameProduct, StringComparison.OrdinalIgnoreCase))
                {
                    foundProducts.Add(item);
                }

            }
            //adicionado os produtos, vai verificar quantos resultados foram encontrados
            if (foundProducts.Count == 0)
            {
                Console.WriteLine("Nenhum produto encontrado com este nome!");
                return;

            }
            else if (foundProducts.Count > 1) //para mais de um produto, vai perguntar para o usuário qual ele escolhe dentre os produtos encontrados
            {

                foreach (var item in foundProducts)
                {
                    Console.WriteLine($"ITEM {indice}");
                    Console.WriteLine(item.ToString()); //exibe as informações dos produtos com índice
                    indice++;
                }

                do
                {

                    do
                    {

                        Console.Write("Insira o índice do produto desejado: "); //faz o usuário escolher um produto entre os encontrados
                        string stringInput = Console.ReadLine()!;
                        if(int.TryParse(stringInput, out indice))
                        {
                            break;
                        }
                        Console.WriteLine("Digite um índice válido!");
                        
                    } while (true);
                    


                    if (indice > 0 && indice <= foundProducts.Count)
                    {
                        indice--;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Insira um índice válido: ");
                    }

                } while (true);

            }
            else //opção caso tenha encontrado apenas 1 resultado
            {
                indice = 0;
            }

            Console.WriteLine(foundProducts[indice].ToString()); //retorna as informações do produto

            //verifica se ele quer editar o produto ou voltar para o menu principal
            int option;
            do
            {
                //apresenta as opções do menu e recebe o input
                Console.Write("\n1 - Editar produto \n2 - Voltar para o menu de produtos");
                string? inputOption = Console.ReadLine();

                if (int.TryParse(inputOption, out option) && (option == 1 || option == 2))
                {
                    break;
                }

                Console.WriteLine("Opção inválida, digite 1 ou 2");
            } while (true);

            if(option == 2)
            {
                return;
            }

            //apresenta as opções do menu
            bool leave = false;
            while (!leave )
            {

                Console.Clear();
                Console.Write($"""
                    ====== EDIÇÕES DISPONÍVEIS DO PRODUTO ======
                    1 - Editar Nome
                    2 - Editar Valor de Venda
                    3 - Editar Status do Produto
                    4 - Sair da área do Produto
                    
                    Digite a opção desejada: 
                    """);

                //recebe o input
                do
                {
                    string? inputOption = Console.ReadLine();

                    if (int.TryParse(inputOption, out option) && (option > 0 && option <= 4))
                    {
                        break;
                    }

                    Console.WriteLine("Opção inválida!");
                } while (true);

                //ramificação das opções 
                switch (option)
                {

                    case 1:
                        foundProducts[indice].EditName();
                        Console.Clear();
                        Console.WriteLine("NOME EDITADO!");
                        Console.WriteLine(foundProducts[indice].ToString());
                        break;

                    case 2:
                        foundProducts[indice].SetSalePrice();
                        Console.Clear();
                        Console.WriteLine("VALOR DE VENDA EDITADO!");
                        Console.WriteLine(foundProducts[indice].ToString());
                        break;

                    case 3:
                        foundProducts[indice].SetStatus();
                        Console.Clear();
                        Console.WriteLine("STATUS MODIFICADO!");
                        Console.WriteLine(foundProducts[indice].ToString());
                        break;

                    case 4:
                        Console.Clear();
                        Console.WriteLine("Hasta la vista!");
                        Thread.Sleep(1500);
                        leave = true;
                        break;
                }


            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void NavigateProducts(List<Product> listProducts) //navega pelos produtos válidos
    {
        int index = 0;
        int option = 0;
        if (listProducts == null || listProducts.Count() == 0)  //verifica se tem algum produto cadastrado
        {
            Console.WriteLine("Não tem nenhum produto cadastrado ativo!");
            Thread.Sleep(2000);
            Console.Clear();
            return;

        }
        do
        {

            if (listProducts[index].Status == EStatus.Ativo) //mostra o produto se ele estiver com o status ativo
            {
                Console.WriteLine(listProducts[index].ToString());
            }
            else if (listProducts[index] != listProducts[listProducts.Count - 1])
            {
                index++;
                continue;
            }
            else
            {
                Console.WriteLine("Você chegou ao último produto válido!");
            }

            Console.Write($"""
            
            1 - Começo | 2 - Anterior | 3 - Próximo | 4 - Último | 5 - Sair
            Digite uma opção: 
            """);

            string? inputOption = Console.ReadLine();

            //de acordo com a opção inserida ramifica e segue o fluxo até digitar a opção de saída.
            if (int.TryParse(inputOption, out option) && (option > 0 && option <= 5))
            {
                switch (option)
                {
                    case 1:
                        index = 0;
                        break;

                    case 2:
                        if (index > 0)
                        {
                            index--;
                        }
                        else
                        {
                            Console.WriteLine("Você chegou ao primeiro produto cadastrado ativo!");
                        }
                        break;

                    case 3:
                        if (index < listProducts.Count() - 1)
                        {

                            index++;
                        }
                        else
                        {
                            Console.WriteLine("Você chegou ao último produto cadastrado ativo!");
                        }
                        break;

                    case 4:
                        index = listProducts.Count() - 1;
                        break;

                    case 5:
                        return;
                }
            }
            else
            {
                Console.WriteLine("Digite um número válido.");
            }

        } while (option != 5);
    }



}