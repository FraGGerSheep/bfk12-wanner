namespace BFK12_06_10_2026
{
    public class Program
    {
        public static void Main(string[] args)
        {
            int n = ReadOddOrder();

            int[,] square = GenerateMagicSquare(n);
            int magicNumber = n * (n * n + 1) / 2;

            Console.WriteLine($"\nMagisches Quadrat der Ordnung {n}:");
            PrintSquare(square, n);

            Console.WriteLine($"\nMagische Zahl (Zeilen-, Spalten- und Diagonalsumme): {magicNumber}");
        }
        private static int ReadOddOrder()
        {
            int n;
            while (true)
            {
                Console.Write("Bitte eine ungerade Ordnung n eingeben (ungerade Zahl kleiner als 20): ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out n))
                {
                    if (n <= 0)
                    {
                        Console.WriteLine("Fehler: Die Ordnung muss groesser als 0 sein.\n");
                    }
                    else if (n >= 20)
                    {
                        Console.WriteLine("Fehler: Die Ordnung muss kleiner als 20 sein.\n");
                    }
                    else if (n % 2 == 0)
                    {
                        Console.WriteLine("Fehler: Nur ungerade Werte von n sind zulaessig.\n");
                    }
                    else
                    {
                        return n;
                    }
                }
                else
                {
                    Console.WriteLine("Fehler: Ungueltige Eingabe. Bitte eine ganze Zahl eingeben.\n");
                }
            }
        }
        
        private static int[,] GenerateMagicSquare(int n)
        {
            int[,] square = new int[n, n];
            int row = 0;
            int col = n / 2;

            for (int num = 1; num <= n * n; num++)
            {
                square[row, col] = num;

                if (num == n * n)
                {
                    break;
                }
                
                int nextRow = (row - 1 < 0) ? n - 1 : row - 1;
       
                int nextCol = (col + 1 == n) ? 0 : col + 1;

                if ((row == 0 && col == n - 1) || square[nextRow, nextCol] != 0)
                {
                    row = row + 1;
                }
                else
                {
                    row = nextRow;
                    col = nextCol;
                }
            }

            return square;
        }
        
        private static void PrintSquare(int[,] square, int n)
        {
            int maxNumber = n * n;
            int cellWidth = maxNumber.ToString().Length + 2;

            for (int r = 0; r < n; r++)
            {
                for (int c = 0; c < n; c++)
                {
                    Console.Write(square[r, c].ToString().PadLeft(cellWidth));
                }
                Console.WriteLine();
            }
        }
    }
}