namespace BFK12_10_11_2026.Models;

public class LKW: KFZ
{
    public LKW(string marke, string modell, int ps, string type) : base(marke, modell, ps, type)
    {
    }

    public override void print()
    {
        Console.WriteLine(this.Marke);
    }
}