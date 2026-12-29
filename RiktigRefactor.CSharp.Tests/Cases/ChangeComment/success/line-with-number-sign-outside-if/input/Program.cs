using System;

class Program
{
    static void Main()
    {
        /*
#if FEATURE
        */
        var total = 3;
        if (total != 3) throw new Exception();
    }
}
