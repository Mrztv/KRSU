namespace Lab10;

public class Part2
{
    public static void Task4()
    {
        Console.WriteLine("Task 4");
        int[] array = new int[100];
        Random random = new Random();
        for (int i = 0; i < array.Length; i++)
        {
            array[i] = random.Next(-100, 100);
            Console.Write(array[i] + " ");
        }
        Console.WriteLine();

        var positiveTwoDigits = array.Where(x => x > 0 && Math.Abs(x) > 10 && Math.Abs(x) < 100).OrderBy(x => x);
        foreach (var item in positiveTwoDigits)
        {
            Console.Write(item + " ");
        }

        Console.WriteLine();
    }
}