namespace BFK_Vererbung_Uebung_12_03_11_2026.Models;

public abstract class Resident
{
    private int income;

    public int Income
    {
        get => income;
        set => income = value;
    }

    protected virtual int GetTaxesFromIncome()
    {
        return (income * 0.1 > 1) ?  Convert.ToInt32(Math.Round(income * 0.1)): 1;
    }

    public int GetTax()
    {
        return GetTaxesFromIncome();
    }


}