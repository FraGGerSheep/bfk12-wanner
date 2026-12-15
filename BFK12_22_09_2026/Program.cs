using BFK12_22_09_2026.Models;
using BFK12_22_09_2026.Services;

namespace BFK12_22_09_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var bruch1 = new Bruch(2, 3);
            var bruch2 = new Bruch(3, 4);
            var bruch3 = new Bruch(4, 6);
            bruch3 =  BruchService.SimplifyFraction(bruch3); 
            Console.WriteLine(bruch3.Z +  "/" +  bruch3.N);
            
        }
    
    }
}



