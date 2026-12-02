using System.IO.Compression;

namespace Lab10;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Part 1");
        part1();
        Console.WriteLine("Part 2");
        part2();
        Console.WriteLine("Part 3");
        part3();
        Console.WriteLine("Part 4");
        part4();
        Console.WriteLine("Part 5");
        part5();
        Console.WriteLine("Part 6");
        part6();
    }

    private static void part1()
    {
        Part1.Task1();
        Part1.Task2();
        Part1.Task3();
        Part1.Task4();
    }

    private static void part2()
    {
        Part2.Task4();
    }

    private static void part3()
    {
        Part3.Task4();
    }

    private static void part4()
    {
        Part4.Task4();
    }

    private static void part5()
    {
        Part5.Task4("in.txt", "out.txt");
    }

    private static void part6()
    {
        Part6.Task4();
    }
}











