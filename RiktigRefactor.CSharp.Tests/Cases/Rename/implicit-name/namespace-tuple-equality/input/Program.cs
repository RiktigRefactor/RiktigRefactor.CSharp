using System;

class Program
{
    static void Main()
    {
        int result = App.Inner.Source.Use(new Model.Bag());
        Console.WriteLine(result);
        if (result != 1)
            throw new Exception("Tuple equality used the wrong operators: " + result);
    }
}
