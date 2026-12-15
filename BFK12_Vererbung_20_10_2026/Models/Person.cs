namespace BFK12_Vererbung_20_10_2026.Models;

public class Person
{
   private int x;
  
   public Person(int x)
   {
      this.x = x;
      Console.WriteLine("Person erstellt");
   }

   protected int X
   {
      get => x;
      set => x = value;
   }
}

public class Schueler: Person
{
   public Schueler(int x): base(x)
   {
   
     
      Console.WriteLine("Schueler erstellt");
      Console.WriteLine(X);
   }
}