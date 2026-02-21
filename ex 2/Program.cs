class Program
{
    static int ExibeLista(int n1, int n2, int i)
    {
        if (i > n2)
            return i;
        else
        {
            System.Console.WriteLine($"{i}°) {n1} x {i} = {n1 * i}");
            return ExibeLista(n1, n2, i + 1);
        }
    }
    static void Main()
    {
        int n1, n2, i = 1;
        System.Console.WriteLine("Insira o primeiro número");
        n1 = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Insira o segundo número");
        n2 = int.Parse(Console.ReadLine());
        System.Console.WriteLine("A tabela de multiplicação destes dois números é:");
        ExibeLista(n1, n2, i);
    }
}