namespace BFK12_Recursion_17_11_2026;

class Program
{
    static void Main(string[] args)
    {
        NullPlace nullPlace = new NullPlace();
        Console.WriteLine(nullPlace.NullRek(-3, 1));
    }

    static int Fakt(int n)
    {
        if (n == 1)
        {
            return 1;
        }

        return n * Fakt(n - 1);
    }
    
}

class NullPlace
{
    public double Fct(double value)
    {
        return -3 * value * value + 2;
        
    }

    public double NullIt(double left, double right)
    {
        double yl, yr, mid, yMid;

        while(true)
        {
            
            yl= Fct(left);
            yr = Fct(right);
            mid = (left + right)/ 2;
            yMid = Fct(mid);
            
            if (Math.Abs(yMid) < 0.0001)
            {
                return mid;
            }

            Console.WriteLine($"Mid: {mid}, YMid: {yMid}");
            if (yl > 0 && yMid > 0 || yl < 0 && yMid < 0)
            {
                left = mid;
            }
            else
            {
                right = mid;
            }
        }
    }

    public double NullRek(double left, double right)
    {
        double yl, yr, mid, yMid;
        
        yl= Fct(left);
        yr = Fct(right);
        mid = (left + right)/ 2;
        yMid = Fct(mid);
            
        if (Math.Abs(yMid) < 0.0001)
        {
            return mid;
        }

        Console.WriteLine($"Mid: {mid}, YMid: {yMid}");
        if (yl > 0 && yMid > 0 || yl < 0 && yMid < 0)
        {
            return NullRek(mid, right);
        }

        return NullRek(left, mid);
    }
}