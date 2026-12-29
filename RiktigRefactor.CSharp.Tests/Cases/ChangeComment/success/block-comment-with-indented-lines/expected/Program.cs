using System;

class Program
{
    static void Main()
    {
        var total = 3;
        /*
        Adds:

          one
        */
        total++;
        if (total != 4) throw new Exception();
    }
}
