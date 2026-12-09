using System;

class Program
{
    static void Main()
    {
        var sum = App.Inner.Source.Use(new Model.Bag());
        Console.WriteLine(sum);
        if (sum != 2)
            throw new Exception("The loop must deconstruct with the First extension, got " + sum);
    }
}
