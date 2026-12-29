using System;

class Program
{
    static void Main()
    {
        var total = 3; // one
        total += 10;   // two
        total += 100;  // three
        if (total != 113) throw new Exception();
    }
}
