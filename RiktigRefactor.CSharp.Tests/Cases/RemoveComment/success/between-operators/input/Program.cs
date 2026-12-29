using System;

class Program
{
    static void Main()
    {
        var total = 3;
        if (5 -/* minus */-total != 8) throw new Exception();
    }
}
