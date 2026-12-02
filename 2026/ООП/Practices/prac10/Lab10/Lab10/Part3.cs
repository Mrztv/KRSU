using System.ComponentModel;

namespace Lab10;

public class Part3
{
    public static void Task4()
    {
        Console.WriteLine("Task 4");
        int[] A = new int[100];
        Random random = new Random();
        for (int i = 0; i < A.Length; i++)
        {
            A[i] = random.Next(1, 100);
            Console.Write($"{A[i]} ");
        }
        Console.WriteLine();

        var result = A
            .Select((x, i) => x * (i+1))
            .Where(x => Math.Abs(x)>10 && Math.Abs(x) < 100).Reverse();

        foreach (var item in result)
        {
            Console.Write($"{item} ");
        }
        Console.WriteLine();

    }
}