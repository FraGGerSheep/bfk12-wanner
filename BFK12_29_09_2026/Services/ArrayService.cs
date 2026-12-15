namespace BFK12_29_09_2026.Services;

public static class ArrayService
{

    public static int[] AddValueToArray(int value,int place,int[] array)
    {
       array[place] = value;
       return array;
    }

    public static void PrintArray(int[] array)
    {
        Array.Sort(array);
        Array.Reverse(array);
        foreach (var value in array)
        {
            Console.WriteLine(value);
        }
        
    }

    public static bool ValueExists(int[] array, int value)
    {
        var tempArray =(int[]) array.Clone();
        Array.Sort(tempArray);
        if (Array.BinarySearch(tempArray, value)< 0)
        {
            return false;
        }
        
        return true;
        
    }

    public static int Find(int[] array, int value)
    {
        var temp = Array.FindAll(array, x => x == value);
        return temp.Length;
        
    }

}