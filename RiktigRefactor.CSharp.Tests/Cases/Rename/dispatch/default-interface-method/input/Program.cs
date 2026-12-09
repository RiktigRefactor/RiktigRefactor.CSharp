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
        var viaInterface = ((IGreeter)greeter).Greet();
        Console.WriteLine(viaInterface);
        if (viaInterface != "default")
            throw new Exception("Interface call must still run the default method, got " + viaInterface);
    }
}
