using System;

class Program
{
    static void Main()
    {
        var total = 3; // one
                       // two
                       // three
        total++;
        if (total != 4) throw new Exception();
    }
}
