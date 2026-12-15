namespace BFK12_10_11_2026.Models;

public abstract class KFZ
{
    private string marke;
    private string modell;
    private int ps;
    private string type;

    protected KFZ(string marke, string modell, int ps, string type)
    {
        this.marke = marke;
        this.modell = modell;
        this.ps = ps;
        this.type = type;
    }
    
    public string Marke
    {
        get => marke;
    }

    public string Modell
    {
        get => modell;
    }

    public int Ps
    {
        get => ps;
    }

    public string Type
    {
        get => type;
    }

    public abstract void print();
}