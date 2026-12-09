using System;

class Program
{
    static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        var square = (int x = 3) => x * x;
        var many = (params int[] all) => all.Length;
        var text = $"{square()} {many(1, 2)} {Twice(square(2))}";
        Console.WriteLine(text);
        if (text != "9 2 8")
            throw new Exception("Unexpected result: " + text);
    }
}
