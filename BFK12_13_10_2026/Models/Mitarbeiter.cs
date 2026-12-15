namespace BFK12_13_10_2026.Models;

public class Mitarbeiter
{
    private int belastung;
    private string name;
    private string vorname;
    private int number;

    public Mitarbeiter(int belastung, string name, string vorname, int number)
    {
        this.belastung = belastung;
        this.name = name;
        this.vorname = vorname;
        this.number = number;
    }
    public Mitarbeiter(string name, string vorname, int number)
    {
        this.name = name;
        this.vorname = vorname;
        this.number = number;
    }

    public int Belastung
    {
        get => belastung;
        set => belastung = value;
    }

    public string Name
    {
        get => name;
        set => name = value;
    }

    public string Vorname
    {
        get => vorname;
        set => vorname = value;
    }

    public int Number
    {
        get => number;
        set => number = value;
    }
}