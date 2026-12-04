using System;

interface IGreeter
{
    string Greet() => "default";
}

class Greeter : IGreeter
{
    public string /*|*/Hello() => "own";
}

class Program
{
    static void Main()
    {
        var greeter = new Greeter();
        Console.WriteLine(greeter.Hello());
        Console.WriteLine(((IGreeter)greeter).Greet());
    }
}
