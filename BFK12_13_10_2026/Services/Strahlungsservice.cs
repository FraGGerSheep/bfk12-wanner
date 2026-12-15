using BFK12_13_10_2026.Models;

namespace BFK12_13_10_2026.Services;

public class Strahlungsservice
{
    private string belastung;
    private List<Mitarbeiter> mitarbeiterList = new List<Mitarbeiter>();

    public Strahlungsservice()
    {
        mitarbeiterList = new List<Mitarbeiter>();
        ReadMitarbeiter();
        ReadStrahlung();
    }

    public List<Mitarbeiter> KrankeMitarbeiter()
    {
        return mitarbeiterList;
    }
    
    private void ReadMitarbeiter()
    {
        var fs = new FileStream("C://tmp//Mitarbeiter.txt", FileMode.Open,  FileAccess.Read);
        using var sr = new StreamReader(fs);
        var txt  = sr.ReadToEnd();
        var i = 0;
        sr.Close();
        fs.Close();
        foreach (var row in txt.Split("\n"))
        {
            if (i == 0)
            {
                i++;
                continue;
            }

            Console.WriteLine();
            var rowContent = row.Split(";");
            mitarbeiterList.Add(new Mitarbeiter(rowContent[2], rowContent[1], Convert.ToInt32(rowContent[0])));
        }
        
    }
    
    private void ReadStrahlung()
    {
        var fs = new FileStream("C://tmp//Strahlung.txt", FileMode.Open,  FileAccess.Read);
        using var sr = new StreamReader(fs);
        var txt  = sr.ReadToEnd();
        var i = 0;
        
        foreach (var row in txt.Split("\n"))
        {
            if (i == 0)
            {
                i++;
                continue;
            }
            var rowContent = row.Split(";");
            var mitarbeiter =  mitarbeiterList.First(x => x.Number == Convert.ToInt32(rowContent[0]));
            mitarbeiter.Belastung += Convert.ToInt32(rowContent[2]);
            var index =  mitarbeiterList.FindIndex(x => x.Number == mitarbeiter.Number);
            if (index != -1)
            {
                mitarbeiterList[index] = mitarbeiter;
            }
        }
       
    }
    public void Strahlung()
    {
        mitarbeiterList = [..mitarbeiterList.Where(x=>x.Belastung >= 500)];
    }
    
}