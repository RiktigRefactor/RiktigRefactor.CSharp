using System;

class Program
{
    static int Negate(int number)
    {
        return/*[*/-number/*]*/;
    }

    static void Main()
    {
        if (Negate(2) != -2)
        {
            throw new Exception("wrong number");
        }
    }
}
