using System;

class Program
{
    static string Greet(object person) => "someone";

    static string /*|*/GreetByName(string person) => person;

    static void Main()
    {
        dynamic person = "Ada";
        Console.WriteLine(Greet(person));
        Console.WriteLine(GreetByName("Bo"));
    }
}
