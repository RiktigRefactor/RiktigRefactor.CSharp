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
        var answer = animal is Cat lives ? "yes" : "no";
        Console.WriteLine(answer);
        if (answer != "no") throw new Exception("A string is not a Cat.");
    }
}
