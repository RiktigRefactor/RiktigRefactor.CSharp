using System;

class Program
{
    static void Main()
    {
        /*[*/var size = (width: 2, height: 3);/*]*/
        Console.WriteLine(size.width * size.height);
        if (size.width * size.height != 6)
            throw new Exception("Wrong size");
    }
}
