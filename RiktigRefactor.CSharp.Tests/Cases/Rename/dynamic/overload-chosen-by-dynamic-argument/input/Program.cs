using System;

class Greeter
{
    public string Greet(object person) => "someone";

    public string /*|*/Greet(string person) => person;
}

class Program
{
    static void Main()
    {
        var greeter = new Greeter();
        foreach (dynamic person in new object[] { "Ada", 5 })
        {
            Console.WriteLine(greeter.Greet(person));
        }
    }
}
