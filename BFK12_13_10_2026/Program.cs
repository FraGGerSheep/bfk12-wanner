using BFK12_13_10_2026.Services;

namespace BFK12_13_10_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var strahlungsservice = new Strahlungsservice();
            strahlungsservice.Strahlung();
            var mitarbeiterList =  strahlungsservice.KrankeMitarbeiter();
            foreach (var mitarbeiter in mitarbeiterList)
            {
                Console.WriteLine($"\n Name: {mitarbeiter.Name}\n Vorname: {mitarbeiter.Vorname}\n Bestrahlung: {mitarbeiter.Belastung}");
            }

        }
    }
}

