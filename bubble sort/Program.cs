//bubble sorting
using System;
public class Program
{
    public static void Main()
    {
        int[] arr = { 10, 50, 30, 40, 20 };
        Console.WriteLine("Before sorting: ");
        foreach (int num in arr)
        {
            Console.WriteLine(num + " ");
        }
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("\n after sorting of an array: ");
        foreach (int num in arr)
        {
            Console.WriteLine(num + " ");
        }
    }
}


