struct Livro
{
    public string titulo;
    public string autor;
    public string genero;
    public int ano;

    public Livro CriarLivro(string t, string au, string g, int an)
    {
        Livro l = new Livro();
        l.titulo = t;
        l.autor = au;
        l.genero = g;
        l.ano = an;
        return l;
    }
    public void Manutencao(ref Livro l)
    {
        Console.Clear();
        int op = 1000;
        do
        {
            System.Console.WriteLine("1) Alterar Autor\n2) Alterar Título\n3) Alterar Gênero\n4) Alterar Ano\n0) Encerrar");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 0:
                    System.Console.WriteLine("Encerrando...");
                    break;

                case 1:
                    System.Console.WriteLine(l.autor);
                    System.Console.WriteLine("\nInsira o novo autor");
                    l.autor = Console.ReadLine();
                    break;

                case 2:
                    System.Console.WriteLine(l.titulo);
                    System.Console.WriteLine("\nInsira o novo título");
                    l.titulo = Console.ReadLine();
                    break;

                case 3:
                    System.Console.WriteLine(l.genero);
                    System.Console.WriteLine("\nInsira o novo genero");
                    l.genero = Console.ReadLine();
                    break;

                case 4:
                    System.Console.WriteLine(l.ano);
                    System.Console.WriteLine("\nInsira o novo ano");
                    l.ano = int.Parse(Console.ReadLine());
                    break;
                default:
                    System.Console.WriteLine("Insira uma opção válida.");
                    break;
            }
        } while (op != 0);
    }

    public bool Modernismo(ref Livro l)
    {
        if (l.ano >= 1930 && l.ano <= 1945)
            return true;
        else
            return false;
    }
    public bool Barroco(ref Livro l)
    {
        if (l.ano >= 1601 && l.ano <= 1768)
            return true;
        else
            return false;
    }
}
class ProgramD
{
    static void Main()
    {
        Livro l = new Livro();
        bool livro = false;
        int op = 100000;
        string titulo, autor, genero;
        int ano;
        do
        {
            System.Console.WriteLine("1) Criar Livro\n2) Manutenção\n 3) Verificar se é Modernismo\n 4) Verificar se é Barroco\n0) Encerrar");
            op = int.Parse(Console.ReadLine());
            switch (op)
            {
                case 0:
                    System.Console.WriteLine("Encerrando...");
                    break;
                case 1:
                    l = new Livro();
                    System.Console.WriteLine("Insira o Título do Livro");
                    titulo = Console.ReadLine();
                    System.Console.WriteLine("Insira o Autor do Livro");
                    autor = Console.ReadLine();
                    System.Console.WriteLine("Insira o Gênero do Livro");
                    genero = Console.ReadLine();
                    System.Console.WriteLine("Insira o Ano do Livro");
                    ano = int.Parse(Console.ReadLine());
                    l = l.CriarLivro(titulo, autor, genero, ano);
                    livro = true;
                    break;
                case 2:
                    if (livro)
                    {
                        l.Manutencao(ref l);
                        break;
                    }
                    else
                        System.Console.WriteLine("Livro não existe, adicione um");
                    break;
                case 3:
                    if (livro)
                    {
                        if (l.Modernismo(ref l))
                            System.Console.WriteLine("É modernista");
                        else
                            System.Console.WriteLine("Não é modernista");
                        break;
                    }
                    else
                        System.Console.WriteLine("Livro não existe, adicione um");
                    break;
                case 4:
                    if (livro)
                    {
                        if (l.Barroco(ref l))
                            System.Console.WriteLine("É Barroco");
                        else
                            System.Console.WriteLine("Não é Barroco");
                        break;
                    }
                    else
                        System.Console.WriteLine("Livro não existe, adicione um");
                    break;
                default:
                    System.Console.WriteLine("Insira uma opção válida");
                    break;
            }
        } while (op != 0);
    }
}