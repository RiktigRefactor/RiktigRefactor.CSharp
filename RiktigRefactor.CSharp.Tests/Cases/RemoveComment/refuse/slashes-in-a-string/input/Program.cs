using System;

class Program
{
    static void Main()
    {
        var text = "a // b";
        if (text.Length != 6) throw new Exception();
    }
}
