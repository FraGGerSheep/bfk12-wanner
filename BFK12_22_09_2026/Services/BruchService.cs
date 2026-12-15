using BFK12_22_09_2026.Models;

namespace BFK12_22_09_2026.Services;

public static class BruchService
{

    public static Bruch Multiply(Bruch bruch1, Bruch bruch2)
    {
        return new Bruch(bruch1.Z * bruch2.Z, bruch1.N * bruch2.N);
        
    }

    public static Bruch Addition(Bruch bruch1, Bruch bruch2)
    { 
        int n = CalculateCommonDenominator(bruch1.N, bruch2.N);
        
        int z1 = bruch1.Z * bruch2.N;
        int z2 = bruch2.Z * bruch1.N;
        
        return new Bruch(z1 + z2, n);

    }
    
    public static Bruch Subtract(Bruch bruch1, Bruch bruch2)
    {
        int n = CalculateCommonDenominator(bruch1.N, bruch2.N);
        
        int z1 = bruch1.Z * bruch2.N;
        int z2 = bruch2.Z * bruch1.N;
        
        return new Bruch(z1 - z2, n);
        
    }
    
    public static Bruch Divide(Bruch bruch1, Bruch bruch2)
    {
        return new Bruch(bruch1.Z * bruch2.N, bruch2.Z / bruch1.N);
    }

    public static Bruch SimplifyFraction(Bruch bruch)
    {

        int i = 2;
        while(i<= Math.Min(Math.Abs(bruch.N), Math.Abs(bruch.Z)))
        { 
            if (bruch.Z % i == 0 && bruch.N % i == 0)
            {
                bruch = new Bruch(bruch.Z/ i, bruch.N/ i);
                i = 2;
            }
            else
            {
                i++;
            }
            
        }

        return bruch;

    }

    private static int CalculateCommonDenominator(int n1, int n2)
    {
        return n1 * n2;
        
    }
    
}