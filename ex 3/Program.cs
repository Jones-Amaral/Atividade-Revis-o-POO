class Program
{
    static double SomaRecursiva(int n, int i, double total)
    {
        if (i > n)
            return total;
        else
            return SomaRecursiva(n, i + 1, total += 1.0 / i);
    }

    static void Main()
    {
        int n, i = 1;
        double total = 0;
        System.Console.WriteLine("Insira o número n");
        n = int.Parse(Console.ReadLine());
        System.Console.WriteLine($"A soma é {SomaRecursiva(n, i, total)}");
    }


}