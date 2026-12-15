namespace BFK12_String_06_10_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            HelloWorld();
            Console.WriteLine(CheckSame("Schule", "Schule"));
            foreach (var value in SplitString("Deine Mudda stinkt nach scheiße"))
            {
                Console.WriteLine(value);
            }
            
        }

        private static void HelloWorld()
        {
            Console.WriteLine("Hello World \n E3FA");
            
        }
        
        private static int CheckSame(string s1, string s2)
        {
            if (s1.Length > s2.Length)
            {
                return 1;
            }
            
            if(s1.Length < s2.Length)
            {
                return -1;
            }

            return 0;
        }

        private static string[] SplitString(string s)
        {
            return s.Split(' ');
        }
    }
}

