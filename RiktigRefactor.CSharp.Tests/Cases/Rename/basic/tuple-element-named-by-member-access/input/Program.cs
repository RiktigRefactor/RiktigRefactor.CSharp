using System;

class Person(string name)
{
    public string Name => name;
}

class Program
{
    static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        var person = new Person("Ada");
        var pair = (person.Name, 1);
        Console.WriteLine($"{pair.Name} {Twice(pair.Item2)}");
    }
}
