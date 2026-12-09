using System;

class Program
{
    static string Greet(object person) => "someone";

    static string /*|*/GreetByName(string person) => person;

    static void Main()
    {
        dynamic person = "Ada";
        string viaDynamic = Greet(person);
        Console.WriteLine(viaDynamic);
        if (viaDynamic != "someone")
            throw new Exception("Dynamic call must still bind to the object overload, got " + viaDynamic);
        Console.WriteLine(GreetByName("Bo"));
    }
}
