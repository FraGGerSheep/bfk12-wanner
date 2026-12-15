namespace BFK12_22_09_2026.Models;

public class Bruch
{
    private int z;
    private int n;
    
    public Bruch(int z, int n)
    {
        this.z = z;
        this.n = n;
    }
    
    public int Z { get => z; set => z = value; }
    public int N { get => n; set => n = value; }
}