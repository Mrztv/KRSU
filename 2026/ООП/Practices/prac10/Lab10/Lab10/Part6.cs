using System.Net.Sockets;

namespace Lab10;

public class Part6
{
    public static void Task4()
    {
        Console.WriteLine("Task 4");
        List<Customer> A = new List<Customer>();
        List<Discount> C = new List<Discount>();

        FileStream fileStreamInA = null;
        FileStream fileStreamInC = null;

        StreamReader readerInA = null;
        StreamReader readerInC = null;

        try
        {

            fileStreamInA = new FileStream("A.txt", FileMode.Open);
            fileStreamInC = new FileStream("C.txt", FileMode.Open);

            readerInA = new StreamReader(fileStreamInA);
            readerInC = new StreamReader(fileStreamInC);

            while (!readerInA.EndOfStream)
            {
                string line = readerInA.ReadLine();
                string[] parts = line.Split('-');
                Customer c = new Customer(int.Parse(parts[1]), int.Parse(parts[2]), parts[0]);
                A.Add(c);
            }

            while (!readerInC.EndOfStream)
            {
                string line = readerInC.ReadLine();
                if (string.IsNullOrEmpty(line)) continue;
                string[] parts = line.Split('-');
                Discount d = new Discount(int.Parse(parts[2]), parts[0], int.Parse(parts[1]));
                C.Add(d);
            }

            var test = A.Join(C,
                    a => a.Id,
                    c => c.CustomerId,
                    (a, c) => new { ShopName = c.ShopName, BirthYear = a.Year, DiscountAmount = c.DiscountAmount })
                .GroupBy(x => new { x.ShopName, x.BirthYear })
                .Select(x => new {ShopName = x.Key.ShopName, BirthYear = x.Key.BirthYear, DiscountAmount = x.Sum(y => y.DiscountAmount)/x.Count() })
                .OrderBy(x => x.ShopName)
                .ThenBy(x => x.BirthYear);

            /*foreach (var c in test)
            {
                Console.WriteLine($"{c.ShopName} {c.BirthYear} {c.DiscountAmount}");
            }*/

            foreach (var g in test)
            {
                Console.WriteLine($"{g.ShopName} {g.BirthYear} {g.DiscountAmount}");
                /*foreach (var d in g)
                {
                    Console.WriteLine($"{d.ShopName} {d.BirthYear} {d.DiscountAmount}");
                }*/
            }
            
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        finally
        {
            readerInA?.Close();
            readerInC?.Close();
            fileStreamInA?.Close();
            fileStreamInC?.Close();
        }
    }
}

internal record Customer(int Id, int Year, string Address);
internal record Discount(int CustomerId, string ShopName, int DiscountAmount);