using System.Xml.Linq;
using System.Globalization;
using System.IO;
public class Product //declarando todas as propriedades dos dos objetos Product
{
    public string Barcode { get; private set; }
    public string Name { get; private set; }
    public decimal SalePrice { get; private set; }
    public DateTime RegistrationDate { get; private set; }
    public DateTime LastSaleDate { get; private set; }
    public EStatus Status { get; private set; }

    //construtor padrão para criação de novos objetos
    public Product(List<Product> products)
    {
        SetName();
        Barcode = SetGenerateBarcode(products);
        SetSalePrice();
        RegistrationDate = SetCurrentDate();
        LastSaleDate = SetCurrentDate();
        Status = EStatus.Ativo;
    }

    //construtor para carregar os dados do arquivo
    private Product(string barcode, string name, decimal salePrice, DateTime registrationDate, DateTime lastSaleDate, EStatus status)
    {
        Name = name;
        Barcode = barcode;
        SalePrice = salePrice;
        RegistrationDate = registrationDate;
        LastSaleDate = lastSaleDate;
        Status = status;
    }

    //lógica para gerar o código de barras
    public string SetGenerateBarcode(List<Product> products)
    {
        int[] vector = new int[13]; //vetor para receber os 13 dígitos
        //requisito da documentação colocar os 3 primeiros dígitos padrões 7, 8 e 9
        vector[0] = 7;
        vector[1] = 8;
        vector[2] = 9;

        bool invalidCode = true; //variável para controlar se o código ainda é inválido
        int sumWeights = 0; //soma dos pesos calculados
        int remainderOfDivisionSum = 0; //resto da divisão da soma dos pesos que define o último dígito, que é o verificador
        string readyBarcode = string.Empty; //declara uma string para retornar quando o código de barras estiver definido e válido
        Random random = new Random(); //utilização da classe Random para gerar um código de barras pro produto.


        while (invalidCode) //enquanto o código for inválido ele continua gerando um novo
        {
            sumWeights = 0; //reinicia as váriaveis necessárias

            //percorre o vetor do código de barras e preenche até a penúltima posição
            for (int i = 3; i <= 11; i++)
            {

                vector[i] = random.Next(0, 10);
            }

            //percorre o vetor do código somando à variável de acordo com o peso para calcular o último dígito.
            for (int i = 1; i <= 12; i++)
            {
                if (i % 2 != 0)
                {
                    sumWeights += (vector[i - 1] * 1);
                }
                else
                {
                    sumWeights += (vector[i - 1] * 3);
                }
            }

            //cálculo do último digito verificador
            remainderOfDivisionSum = sumWeights % 10;
            if (remainderOfDivisionSum == 0)
            {
                vector[12] = 0;
            }
            else
            {
                vector[12] = 10 - remainderOfDivisionSum;
            }

            readyBarcode = string.Concat(vector);

            //verificação de duplicidade de códigos de barra
            if (products != null)
            {
                invalidCode = false;
                foreach (var item in products) //percorre e verifica todos os códigos dos produtos, encontrando um igual ele repete o processo do while
                {
                    if (item.Barcode == readyBarcode)
                    {
                        invalidCode = true;
                        break;
                    }

                }

            }
            else //se não tiver produtos na lista, este vai ser o primeiro, não tendo com quem comparar
            {
                invalidCode = false;
            }

        }

        return readyBarcode;


    }

    //método para definir um nome
    public void SetName()
    {
        do
        {
            string name;
            bool IsValid = true; //variavel booleana para controle de validação
            Console.Write("Digite o nome do produto: ");
            name = Console.ReadLine()!.Trim();


            if (!string.IsNullOrEmpty(name) && name.Length <= 20) //restrições da documentação
            {
                for (int i = 0; i < name.Length; i++) //verifica se todos os caracteres são válidos, letra ou dígito
                {
                    if (!char.IsLetterOrDigit(name, i))
                    {
                        IsValid = false; //se encontrar um número que não seja letra ou dígito ele para define a variável como inválida e sai do laço
                        break;
                    }
                }

                if (IsValid) //só entra se o nome for válido
                {
                    Name = name; //define nome inserido
                    break;
                }

            }

        } while (true);
    }

    //método set para definir preço de venda
    public void SetSalePrice()
    {
        Console.Write("Digite o valor de venda do produto: ");
        do
        {
            if (decimal.TryParse(Console.ReadLine(), out decimal price) && price > 0m && price <= 999.99m) //recebe o input e tenta converter para decimal, entra no if se seguir também as restrições
            {
                price = Math.Round(price, 2); //arrendonda o valor para 2 casas decimais
                if (price == 1000.00m) //se o número inserido foi 999.997 ele arredondará para cima, sendo inválido
                {
                    Console.Write("Digite um valor válido de venda do produto: ");
                    continue;
                }
                SalePrice = price; //retorna o valor caso satisfaça todas as condições
                break;
            }
            else //não entrando no if, nas condições necessárias ele pede novamente 
            {
                Console.Write("Digite um valor válido de venda do produto: ");
            }

        } while (true);


    }

    //método para retornar a data atual
    public DateTime SetCurrentDate()
    {
        return DateTime.Today; //utiliza a classe DateTime e sua propriedade Today que retorna a data atual do sistema e o horário zerado
    }

    //recebe um input para status, método apenas para alteração
    public void SetStatus()
    {
        do
        {

            Console.WriteLine("Digite a situação que deseja para o produto: ");
            Console.Write($"""
            A - Ativo
            I - Inativo
            Sua escolha:        
            """);
            string option = Console.ReadLine()!.ToUpperInvariant(); // recebe o input

            if (option == "A" || option == "I") //se for uma das duas opções entra
            {
                this.Status = option == "A" ? EStatus.Ativo : EStatus.Inativo;
                break;

            }
            else //senão faz o while de novo
            {
                Console.WriteLine("Digite uma opção válida!");
            }
        } while (true);
    }

    //override do ToString para exibição das informações do objeto Product.
    public override string ToString()
    {
        return $"""
            ----- DADOS DO PRODUTO -----
            Cód. de Barras: {Barcode}
            Nome: {Name} 
            Valor de Venda: {SalePrice.ToString("C")}
            Data do Cadastro: {RegistrationDate.ToString("dd/MM/yyyy")}
            Data Última Venda: {LastSaleDate.ToString("dd/MM/yyyy")}
            Status: {Status}
            """;
    }

    //método para retornar uma string pronta com todos os dados do produto para arquivar.
    public string ToFileString()
    {
        return Barcode +
            Name.PadRight(20) +
            ((int)(SalePrice * 100)).ToString().PadLeft(5, '0') +
            RegistrationDate.ToString("ddMMyyyy") +
            LastSaleDate.ToString("ddMMyyyy") +
            Status.ToString()[0];
    }


    internal static bool ValidateFilePath(string filePath, bool createIfMissing = false) //create... recebe o caminho do arquivo e variável booleana para caso precise criar o arquivo
    {
        if (string.IsNullOrWhiteSpace(filePath)) //verifica se existe texto na variável válido
        {
            Console.WriteLine("O caminho do arquivo não pode ser vazio.");
            return false;
        }
        else if (!File.Exists(filePath)) //verifica se o arquivo existe
        {
            if (createIfMissing) //cria o arquivo para gravar
            {
                string? directory = Path.GetDirectoryName(filePath); //recebe apenas o nome da pasta de filePath no caso    
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory)) //veririca se não é nula e o diretório não existe
                {
                    Directory.CreateDirectory(directory); //cria as pastas
                }

                File.Create(filePath).Close(); //cria o arquivo propriamente dito, mas vazio
                return true;
            }
            Console.WriteLine("O arquivo especificado não existe.");
            return false;
        }
        return true;
    }

    public static List<Product> ReadProdcutsFile(string pathFile) //retorna uma lista de produtos lidos do arquivo
    {
        List<Product> productsFileList = new List<Product>();


        if (ValidateFilePath(pathFile)) //verifica se o arquivo existe
        {
            var reader = new StreamReader(pathFile);
            string? line = reader.ReadLine();

            while (line != null)
            {
                //crio as variáveis que são necessárias pra criar um objeto produto
                string barcode, name;
                decimal salePrice;
                DateTime registrationDate, lastSaleDate;
                EStatus status;

                //lê cada parte da linha e guarda na variável
                barcode = line.Substring(0, 13);
                name = line.Substring(13, 20).Trim();
                salePrice = (decimal.Parse(line.Substring(33, 5))) / 100m;
                registrationDate = DateTime.ParseExact(line.Substring(38, 8), "ddMMyyyy", CultureInfo.InvariantCulture);
                lastSaleDate = DateTime.ParseExact(line.Substring(46, 8), "ddMMyyyy", CultureInfo.InvariantCulture);
                status = line.Substring(54, 1) == "A" ? EStatus.Ativo : EStatus.Inativo;

                //cria o produto com as informações, usando o segundo construtor
                Product p = new(barcode, name, salePrice, registrationDate, lastSaleDate, status);

                productsFileList.Add(p); //adiciona à lista de produtos, relaciona a cada linha
                line = reader.ReadLine(); //atualiza a linha

            }
            reader.Close();
        }


        return productsFileList; //retorna a lista pronta com os arquivos
    }

    public static void SaveProductsFile(List<Product> productsList, string pathFile)
    {
        if (ValidateFilePath(pathFile, true))
        {
            //abre o escritor, passa pelos itens da lista de produtos e salva cada produto em cada linha
            var writer = new StreamWriter(pathFile);
            foreach (var item in productsList)
            {
                writer.WriteLine(item.ToFileString());
            }
            writer.Close();

        }
    }

    public void EditName()
    {
        string name;
        bool isValid = false;
        do
        {
            Console.WriteLine("Digite o novo nome do produto: ");
            Console.WriteLine("Caso queira cancelar a edição, aperte Enter!");
            name = Console.ReadLine()!.Trim();

            if (name == "") //apresenta a funcionalidade de cancelar a edição
            {
                Console.Clear();
                Console.WriteLine("Operação de edição cancelada!");
                Thread.Sleep(1500);
                return;
            }

            if (!string.IsNullOrEmpty(name) && name.Length <= 20)
            {
                for (int i = 0; i < name.Length; i++)
                {
                    if (!char.IsLetterOrDigit(name, i)) //verifica se todos os caracteres digitados são válidos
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

                if (isValid) //sendo válido altera o nome da propriedade do objeto e sai do laço
                {
                    Name = name;
                }

            }
            else
            {
                Console.WriteLine("O seu nome ultrapassou o limite de 20 caracteres ou é vazio/nulo");
            }

        } while (isValid == false);
    }


}