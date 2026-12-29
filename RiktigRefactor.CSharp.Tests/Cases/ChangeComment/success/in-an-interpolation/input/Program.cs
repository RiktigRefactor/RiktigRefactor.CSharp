using System;

class Program
{
    static void Main()
    {
        var total = 3;
        if ($"{total /* the count */}" != "3") throw new Exception();
    }
}
