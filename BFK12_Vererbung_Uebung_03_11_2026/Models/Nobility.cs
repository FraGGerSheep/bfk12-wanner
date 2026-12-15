namespace BFK_Vererbung_Uebung_12_03_11_2026.Models;

public class Nobility: Resident
{
    protected override int GetTaxesFromIncome()
    {
        return (Income - 20 * 0.1) > 20 ? Convert.ToInt32(Math.Round(Income - 20 * 0.1)) : 20;
    }
}