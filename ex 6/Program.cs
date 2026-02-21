class Funcionario
{

    public int matricula { get; set; }

    public string nome { get; set; }
    public string departamento { get; set; }
    public double salario { get; set; }
    public DataAdmissao Admis;

    public Funcionario CadastroFuncionario()
    {
        Funcionario f = new Funcionario();
        f.Admis = new DataAdmissao();
        System.Console.WriteLine("Insira o nome do funcionário");
        f.nome = Console.ReadLine();
        System.Console.WriteLine("Insira o departamento do funcionário");
        f.departamento = Console.ReadLine();
        System.Console.WriteLine("Insira o salário do funcionário");
        f.salario = double.Parse(Console.ReadLine());
        System.Console.WriteLine("Insira o dia de admissão");
        f.Admis.dia = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Insira o mes de admissão");
        f.Admis.mes = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Insira o ano de admissão");
        f.Admis.ano = int.Parse(Console.ReadLine());
        return f;
    }
    public void ListaDepartamento(Funcionario[] lista, string dep)
    {
        System.Console.WriteLine($"Funcionários do departamento {dep}");
        foreach (Funcionario x in lista)
        {
            if (x != null && x.departamento == dep)
                System.Console.WriteLine($"Funcionário: {x.nome}");
        }
    }
}
class DataAdmissao
{
    public int dia { get; set; }
    public int mes { get; set; }
    public int ano { get; set; }
}
class Program
{
    static void Main()
    {
        Funcionario[] listaFuncionario = new Funcionario[50];
        Funcionario Func = new Funcionario();
        string departamento = "";
        int opcao = 10, pos = 0;
        do
        {
            System.Console.WriteLine("1) Adicionar Funcionário\n2) Consultar Departamento\n0) Sair");
            opcao = int.Parse(Console.ReadLine());
            switch (opcao)
            {
                case 1:
                    listaFuncionario[pos] = Func.CadastroFuncionario();
                    pos++;
                    break;
                case 2:
                    System.Console.WriteLine("Insira o departamento que deseja listar os funcionários");
                    departamento = Console.ReadLine();
                    Func.ListaDepartamento(listaFuncionario, departamento);
                    break;
                case 0:
                    System.Console.WriteLine("Encerrando...");
                    break;
                default:
                    System.Console.WriteLine("Opção inválida");
                    break;
            }
        } while (opcao != 0);
    }
}