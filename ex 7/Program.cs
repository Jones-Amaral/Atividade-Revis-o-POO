class Vet
{
    public int[] CriaVetor()
    {
        Console.Clear();
        int[] v;
        System.Console.WriteLine("Insira o tamanho do vetor que deseja criar");
        v = new int[int.Parse(Console.ReadLine())];
        return v;
    }
    public void IncluiValor(int[] v)
    {
        Console.Clear();
        int pos;
        System.Console.WriteLine("Insira a posição que deseja inserir um valor");
        pos = int.Parse(Console.ReadLine());
        if (pos > v.Length || pos < 0)
        {
            System.Console.WriteLine("Vetor não possui posições suficientes");
            return;
        }
        else
        {
            System.Console.WriteLine("Insira o valor que deseja inserir");
            v[pos - 1] = int.Parse(Console.ReadLine());
        }
    }
    public void RecuperaValor(int[] v)
    {
        Console.Clear();
        int pos;
        System.Console.WriteLine("Insira a posição que deseja recuperar o valor");
        pos = int.Parse(Console.ReadLine());
        if (pos >= v.Length || pos < 0)
        {
            System.Console.WriteLine("Vetor não possui essa posição");
        }
        else
        {
            System.Console.WriteLine($"O valor é {v[pos - 1]}");
        }
    }
    public void ConsultaValor(int[] v)
    {
        Console.Clear();
        int valor;
        bool encontrado = false;
        System.Console.WriteLine("Insira o valor que deseja consultar se existe no vetor");
        valor = int.Parse(Console.ReadLine());
        for (int i = 0; i < v.Length; i++)
        {
            if (valor == v[i])
            {
                System.Console.WriteLine($"{valor} existe na posição {i + 1}");
                encontrado = true;
            }
        }
        if (!encontrado)
            System.Console.WriteLine("O valor não foi encontrado");
    }
    public void Soma(int[] v)
    {
        Console.Clear();
        int total = 0;
        string opcao;
        System.Console.WriteLine("Deseja somar os pares, impares ou ambos?");
        opcao = Console.ReadLine();
        switch (opcao)
        {
            case "pares":
                total = 0;
                for (int i = 0; i < v.Length; i++)
                {
                    if (v[i] % 2 == 0)
                        total += v[i];
                }
                System.Console.WriteLine($"A soma total de pares é {total}");
                break;

            case "impares":
                total = 0;
                for (int i = 0; i < v.Length; i++)
                {
                    if (v[i] % 2 != 0)
                        total += v[i];
                }
                System.Console.WriteLine($"A soma total de impares é {total}");
                break;

            case "ambos":
                total = 0;
                for (int i = 0; i < v.Length; i++)
                {
                    total += v[i];
                }
                System.Console.WriteLine($"A soma total é {total}");
                break;

            default:
                System.Console.WriteLine("Escolha uma opção válida");
                break;
        }
    }
    public void ListaElementos(int[] v)
    {
        Console.Clear();
        for (int i = 0; i < v.Length; i++)
        {
            System.Console.Write($"{v[i]}, ");
        }
    }
}
class Program
{
    static void Main()
    {
        Vet Vetores = new Vet();
        int op = 1000;
        int[] vetor = new int[0];
        do
        {
            System.Console.WriteLine("1)Criar um vetor \n2)Incluir valor \n3)Recuperar valor \n4)Consultar valor \n5)Somar Elementos \n6)Listar todos os valores \n0)Sair");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 0:
                    System.Console.WriteLine("Encerrando...");
                    break;
                case 1:
                    vetor = Vetores.CriaVetor();
                    break;
                case 2:
                    if (vetor.Length == 0)
                        System.Console.WriteLine("Crie um vetor primeiro");
                    else
                        Vetores.IncluiValor(vetor);
                    break;
                case 3:
                    if (vetor.Length == 0)
                        System.Console.WriteLine("Crie um vetor primeiro");
                    else
                        Vetores.RecuperaValor(vetor);
                    break;
                case 4:
                    if (vetor.Length == 0)
                        System.Console.WriteLine("Crie um vetor primeiro");
                    else
                        Vetores.ConsultaValor(vetor);
                    break;
                case 5:
                    if (vetor.Length == 0)
                        System.Console.WriteLine("Crie um vetor primeiro");
                    else
                        Vetores.Soma(vetor);
                    break;
                case 6:
                    if (vetor.Length == 0)
                        System.Console.WriteLine("Crie um vetor primeiro");
                    else
                        Vetores.ListaElementos(vetor);
                    break;
                default:
                    System.Console.WriteLine("insira uma opção válida");
                    break;
            }
            Console.ReadKey();
        } while (op != 0);
    }
}