using System;

class /*|*/Cat
{
}

class Program
{
    const int lives = 9;

    static void Main()
    {
        object animal = "text";
        Console.WriteLine(animal is Cat lives ? "yes" : "no");
    }
}
