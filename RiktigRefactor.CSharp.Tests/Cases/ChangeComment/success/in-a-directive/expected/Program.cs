using System;

class Program
{
    static void Main()
    {
#pragma warning disable CS0219 // nothing reads it
        var unused = 1;
#pragma warning restore CS0219
        var total = 3;
        if (total != 3) throw new Exception();
    }
}
