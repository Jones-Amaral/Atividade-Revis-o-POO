class Program
{
    static int SomaRecursiva(int n, int i)
    {
        if (i == 1)
            return n;
        else
            return n + SomaRecursiva(n, i - 1);
    }
    static void Main()
    {
        int n1, n2;
        System.Console.WriteLine("Insira o primeiro número");
        n1 = int.Parse(Console.ReadLine());
        System.Console.WriteLine("Insira o segundo número");
        n2 = int.Parse(Console.ReadLine());
        System.Console.WriteLine($"A multiplicação dos números {n1}*{n2} é {SomaRecursiva(n1, n2)}");
    }
}