using System;

class Program
{
    static bool Search(int[] arr, int target)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == target)
                return true;
        }
        return false;
    }

    static void Main()
    {
        int[] arr = new int[5];

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter number: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Enter target number: ");
        int target = int.Parse(Console.ReadLine());

        Console.WriteLine(Search(arr, target));
    }
}
