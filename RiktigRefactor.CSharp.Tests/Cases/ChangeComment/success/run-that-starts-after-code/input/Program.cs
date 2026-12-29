using System;

class Program
{
    static void Main()
    {
        var total = 3; // the first
                       // and the second
        total++;
        if (total != 4) throw new Exception();
    }
}
