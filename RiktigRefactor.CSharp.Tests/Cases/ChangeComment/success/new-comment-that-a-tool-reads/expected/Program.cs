using System;

class Program
{
    static void Main()
    {
        var total = 3; // why // NOSONAR
        if (total != 3) throw new Exception();
    }
}
