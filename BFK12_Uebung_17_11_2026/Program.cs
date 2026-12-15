namespace BFK12_Uebung_17_11_2026;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(Euck(2, 4));
        Console.WriteLine(CalculateInterest(10000, 8, 0.00425));
        Console.WriteLine(Ack(3, 3));
        Console.WriteLine(Hof(10));
    }

    private static int Euck(int m, int n)
    {
        return (n == 0) ? m : Euck(n, m % n);
    }

    private static int Hof(int n)
    {
        if (n is 1 or 2)
        {
            return 1;
        }

        return Hof(n - Hof(n - 1)) + Hof(n - Hof(n - 2));


    }

    private static int Ack(int x, int y)
    {
        if (x == 0)
        {
            return y + 1;
        }

        if (y == 0)
        {
            return Ack(x - 1, 1);
        }

        return Ack(x - 1, Ack(x, y - 1));

    }

    private static double CalculateInterest(double interest, int years, double interestRate)
    {
        if (years == 1)
        {
            return Math.Round(interest * (1 + interestRate), 2);
        }

        return CalculateInterest(Math.Round(interest * (1 + interestRate), 2), years - 1, interestRate);
    }
}