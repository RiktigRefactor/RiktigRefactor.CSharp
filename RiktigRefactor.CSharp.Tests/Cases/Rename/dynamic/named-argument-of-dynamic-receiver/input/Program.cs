using System;

class Greeter
{
    public string Greet(string /*|*/person) => "Hello " + person;
}

class Program
{
    static void Main()
    {
        dynamic greeter = new Greeter();
        Console.WriteLine(greeter.Greet(person: "Ada"));
    }
}
