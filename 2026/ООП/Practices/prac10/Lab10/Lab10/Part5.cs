namespace Lab10;

public class Part5
{
    record Client(int Year, int Month, int Duracity, int Id);
    public static void Task4(string inputFile, string outputFile)
    {
        Console.WriteLine("Task 4");
        List<Client> clients = new List<Client>();
        
        FileInfo fileInfoIn = null;
        FileStream fileStreamIn = null;
        StreamReader readerIn = null;
        
        FileInfo fileInfoOut = null;
        FileStream fileStreamOut = null;
        StreamWriter writerOut = null;
        
        try
        {
            fileInfoIn = new FileInfo(inputFile);
            fileStreamIn = fileInfoIn.OpenRead();
            readerIn = new StreamReader(fileStreamIn);
            while (!readerIn.EndOfStream)
            {
                string line = readerIn.ReadLine();
                string[] columns = line.Split('-');
                int year = int.Parse(columns[0]);
                int month = int.Parse(columns[1]);
                int duracity = int.Parse(columns[2]);
                int id = int.Parse(columns[3]);
                Client c = new Client(year, month, duracity, id);
                clients.Add(c);
            }
            
            
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found");
            return;
        }
        finally
        {
            readerIn?.Close();
            fileStreamIn?.Close();
        }
        
        
        var test = clients
            .GroupBy(x => x.Id)
            .Select(x => new { Id = x.Key, Count = x.Sum(y => y.Duracity) });


        try
        {
            fileStreamOut = new FileStream(outputFile, FileMode.Create);
            writerOut = new StreamWriter(fileStreamOut);
            foreach (var c in test)
            {
                writerOut.WriteLine(c.Count + "-" + c.Id);
            }

            writerOut.Close();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            writerOut?.Close();
            fileStreamOut?.Close();
        }

        


        /*foreach (var item in clients)
        {
            Console.WriteLine($"{item.Year}-{item.Month}-{item.Duracity}-{item.Id}");
        }*/
    }
}