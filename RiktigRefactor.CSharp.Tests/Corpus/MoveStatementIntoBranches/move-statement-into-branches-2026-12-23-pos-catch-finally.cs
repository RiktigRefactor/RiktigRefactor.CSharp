// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;

class P
{
    static void Log(object? o) => Console.WriteLine(o);

    static void Run(int k)
    {
        try
        {
            throw new Exception("x");
        }
        catch (Exception ex)
        {
            if (k % 2 == 0)
            {
                Log("t");
            }
            else
            {
                Log("e");
            }
            /*@a*/Log(ex.Message + k);
        }
        finally
        {
            if (k % 2 == 0)
            {
                Log("ft");
            }
            else
            {
                Log("fe");
            }
            /*@b*/Log("fin" + k);
        }
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}

