using System;

class Program
{
    static void Main()
    {
        if (Total() != 3) throw new Exception();
    }

    static int Total() { var total = 3; return/* the count */total; }
}
