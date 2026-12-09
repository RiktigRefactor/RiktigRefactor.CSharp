using System;

record Shape;

record Circle : Shape;

class Program
{
    static int /*|*/Count() => 1;

    static void Main()
    {
        var total = new Circle() == new Circle() ? Count() : 0;
        Console.WriteLine(total);
        if (total != 1)
            throw new Exception("Equal records must compare equal, got " + total);
    }
}
