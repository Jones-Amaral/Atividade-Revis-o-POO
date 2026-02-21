class Program
{
    static string ConverteBinário(int n, string numBi)
    {
        if (n == 0)
            return numBi;
        else
        {
            numBi = $"{n % 2} " + numBi;
            return ConverteBinário(n / 2, numBi);
        }
    }
    static void Main()
    {
        int n;
        string num = "";
        System.Console.WriteLine("Insira um número para converter para binário");
        n = int.Parse(Console.ReadLine());
        if (n > 0)
        {
            System.Console.WriteLine(ConverteBinário(n, num));
        }
        else
            System.Console.WriteLine("0 em binário é 0 em decimal! :)");
    }
}