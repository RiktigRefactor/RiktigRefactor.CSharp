using System;

class Program
{
    static void Main()
    {
        var total = 3; // NOSONAR
        if (total != 3) throw new Exception();
    }
}
