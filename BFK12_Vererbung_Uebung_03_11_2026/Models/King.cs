namespace BFK_Vererbung_Uebung_12_03_11_2026.Models;

public class King: Resident
{
    protected override int GetTaxesFromIncome()
    {
        return 0;
    }
    
}