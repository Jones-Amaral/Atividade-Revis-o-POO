class Program
{
    static int SomaVetor(int[] v, int i)
    {
        if (i == v.Length)
            return 0;
        else
            return v[i] + SomaVetor(v, i + 1);
    }
    static void Main()
    {
        int[] v = new int[10];
        int cont = 0;
        Random aleatorio = new Random();
        for (int i = 0; i < 10; i++)
        {
            v[i] = aleatorio.Next(0, 50);
        }
        for (int i = 0; i < 10; i++)
        {
            System.Console.Write($"{v[i]}, ");
        }
        System.Console.WriteLine("\n------------------------------------------");
        System.Console.WriteLine($"A soma do vetor é {SomaVetor(v, cont)}");
        System.Console.WriteLine("------------------------------------------");

    }
}