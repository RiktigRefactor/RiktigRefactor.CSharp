using System;

class Person(string name)
{
    public string Name => name;
}

class Program
{
    static int Twofold(int number) => number * 2;

    static void Main()
    {
        var person = new Person("Ada");
        var pair = (person.Name, 1);
        Console.WriteLine($"{pair.Name} {Twofold(pair.Item2)}");
        if (pair.Name != "Ada" || Twofold(pair.Item2) != 2)
        {
            throw new Exception("Expected Ada and 2 but was " + pair.Name + " and " + Twofold(pair.Item2));
        }
    }
}
