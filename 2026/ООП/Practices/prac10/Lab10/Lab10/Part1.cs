namespace Lab10;

public class Part1
{
    public static void Task1()
    {
        Console.WriteLine("Task 1");
        int[] arr = new []{1, 2, -1, 3, 4, -5};
        var firstPositive = arr.Where(x => x>=0).First();
        Console.WriteLine(firstPositive);
        var lastNegative = arr.Where(x => x<0).Last();
        Console.WriteLine(lastNegative);
    }

    public static void Task2()
    {
        Console.WriteLine("Task 2");
        Random random = new Random();
        int A = 4;
        int[] B = new int[100];
        for (int i = 0; i < B.Length; i++)
        {
            B[i] = random.Next(1000);
        }

        foreach (var item in B)
        {
            Console.Write($"{item} ");
        }
        Console.WriteLine();
        
        var endA = B.Where(x => x%10==A).FirstOrDefault(0);

        Console.WriteLine(endA);
    }

    public static void Task3()
    {
        Console.WriteLine("Task 3");
        Random random = new Random();
        int A = 15;
        string[] B = new string[10];
        for (int i = 0; i < B.Length; i++)
        {
            int k = random.Next(10, 16);
            // int k = 15;
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            for (int j = 0; j < k; j++)
            {
                B[i]  += chars[random.Next(chars.Length)];
            } 
            Console.WriteLine(i+1 + ": " + B[i] + " " + B[i].Length);
        }

        var lastString = B.Where(str => str.Length==A && char.IsDigit(str[0])).LastOrDefault("Нет");
        Console.WriteLine(lastString);

    }

    public static void Task4()
    {
        Console.WriteLine("Task 4");
        Random random = new Random();
        char C = 'J';
        string[] A = new string[10];
        for (int i = 0; i < A.Length; i++)
        {
            int k = random.Next(1, 10);
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for (int j = 0; j < k; j++)
            {
                A[i]  += chars[random.Next(chars.Length)];
            }
            Console.WriteLine(i+1 + ": " + A[i]);
        }

        try
        {
            var last = A.Where(str => str.Last() == C).Single();
            Console.WriteLine(last);
        }
        catch
        {
            Console.WriteLine("ОШИБКА");
        }
        
    }
}