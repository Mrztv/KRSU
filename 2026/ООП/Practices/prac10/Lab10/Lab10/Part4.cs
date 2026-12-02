namespace Lab10;

public class Part4
{
    public static void Task4()
    {
        Console.WriteLine("Task 4");
        Random random = new Random();
        int length = random.Next(10, 20);
        string[] A = new string[length];
        string[] B = new string[length];
        string[] C = new string[length];
        HashSet<string> stringSet = new HashSet<string>();
        while (stringSet.Count < length * 3)
        {
            string res = "";
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var stringLen = random.Next(1, 10);
            for (int i = 0; i < stringLen; i++)
            {
                res += chars[random.Next(chars.Length)];
            }
            stringSet.Add(res);
        }

        for (int i = 0; i < length*3; i++)
        {
            if (i < length)
            {
                A[i] = stringSet.ElementAt(i);
            }
            else if (i < length*2)
            {
                B[i-length] = stringSet.ElementAt(i);
            }
            else
            {
                C[i-length*2] = stringSet.ElementAt(i);
            }
        }
        A = [.. A.OrderBy(x => x)];
        B = [.. B.OrderBy(x => x)];
        C = [.. C.OrderBy(x => x)];
        
        Console.WriteLine(string.Join(" ", A));
        Console.WriteLine(string.Join(" ", B));
        Console.WriteLine(string.Join(" ", C));
        
        
        var test = A.OrderBy(x=>x)
            .Join(B.OrderBy(x => x),
            a => a[0],
            b => b[0],
            (a, b) => new { A = a, B = b })
            .Join(C.OrderBy(x => x),
                a => a.A[0],
                c => c[0],
                (a,c) => new { A = a.A, B = a.B, C=c });
        foreach (var item in test)
        {
            Console.WriteLine($"{item.A}={item.B}={item.C}");
        }

        /*
        Console.WriteLine("DEBUG");
        Console.WriteLine(string.Join(" ", A));
        Console.WriteLine(string.Join(" ", B));
        Console.WriteLine(string.Join(" ", C));
        Console.WriteLine(A.Length);
        Console.WriteLine(B.Length);
        Console.WriteLine(C.Length);*/

    }
}