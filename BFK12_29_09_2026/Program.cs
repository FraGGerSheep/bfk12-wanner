using BFK12_29_09_2026.Services;

namespace BFK12_29_09_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] a = new int[4];
            int[] feld = new int[101];
            int[]arr = new int[1001];
            int startValue = -50;

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = rnd.Next(5000);
            }
            
            for (int i = 0; i < feld.Length ; i++)
            {
                feld[i] = startValue;
                startValue++;
            }
            
            ArrayService.PrintArray(feld);
            Console.WriteLine($"Value exists: {ArrayService.ValueExists(feld, 1001)}");
            Console.WriteLine($"Max Value: {arr.Max()}");
            Console.WriteLine($"Min Value: {arr.Min()}");

            /*for (int i = 0; i < a.Length; i++)
            {
                ArrayService.AddValueToArray(i, i, a);
            }*/
            
            

        }
    
    }
}