using BFK12_10_11_2026.Models;

namespace BFK12_10_11_2026;

class Program
{
    static void Main(string[] args)
    {
        var lkwList = new List<LKW>();
        var pkwList = new List<PKW>();
        lkwList.Add(new LKW("Bugatti", "Corsa", 200, "lkw"));
        pkwList.Add(new PKW("Opel", "Corsa", 50, "pkw"));
        lkwList.ForEach(lkw => lkw.print());
        pkwList.ForEach(pkw => pkw.print());
    }
}