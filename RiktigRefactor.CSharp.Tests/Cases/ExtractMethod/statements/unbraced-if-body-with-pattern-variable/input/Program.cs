using System;

class Program
{
    static void Main()
    {
        object boxed = 5;
        int result = 0;
        if (result == 0)
            /*[*/result = boxed is int unboxed ? unboxed : -1;/*]*/
        if (result != 5)
        {
            throw new Exception("The pattern should have unboxed 5.");
        }
    }
}
