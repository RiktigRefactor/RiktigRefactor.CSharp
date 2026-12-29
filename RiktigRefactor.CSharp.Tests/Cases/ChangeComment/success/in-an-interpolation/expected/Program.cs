using System;

class Program
{
    static void Main()
    {
        var total = 3;
        if ($"{total /* how many */}" != "3") throw new Exception();
    }
}
