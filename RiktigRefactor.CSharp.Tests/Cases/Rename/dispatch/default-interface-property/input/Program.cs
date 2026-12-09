using System;

interface INamed
{
    string Name => "default";
}

struct Person : INamed
{
    public string /*|*/Title => "own";
}

class Program
{
    static string NameOf<T>(T named)
        where T : INamed
        => named.Name;

    static void Main()
    {
        var person = new Person();
        Console.WriteLine(person.Title);
        Console.WriteLine(NameOf(person));
        if (NameOf(person) != "default") throw new Exception("INamed.Name must still resolve to the interface default.");
    }
}
