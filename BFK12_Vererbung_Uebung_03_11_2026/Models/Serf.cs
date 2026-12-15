namespace BFK_Vererbung_Uebung_12_03_11_2026.Models;

public class Serf: Farmer
{
    protected override int GetTaxesFromIncome()
    {
        return ((Income - 12) <= 0) ? 0 : Convert.ToInt32(Math.Round(Income - 12 * 0.1));
    }
}