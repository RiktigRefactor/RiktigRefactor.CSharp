using System;

class Program
{
    static void Main()
    {
        var total = 3;
        if (total != 3) throw new Exception(); // the count
    }
}

class InterceptsLocationAttribute : Attribute;
