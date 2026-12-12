using System;
using System.Collections.Generic;

struct Numbers
{
    public int Enumerations;

    public List<int>.Enumerator GetEnumerator()
    {
        Enumerations++;
        return new List<int> { 1, 2 }.GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        var numbers = new Numbers();
        /*[*/foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }/*]*/

        Console.WriteLine(numbers.Enumerations);
        if (numbers.Enumerations != 1)
            throw new Exception("Enumerations was " + numbers.Enumerations);
    }
}
