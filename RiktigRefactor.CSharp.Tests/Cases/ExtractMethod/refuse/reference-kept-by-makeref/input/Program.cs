using System;

class Program
{
    static void Main()
    {
        int level = 1;
        TypedReference reference = __makeref(level);
        /*[*/level = 2;/*]*/
        if (__refvalue(reference, int) != 2)
        {
            throw new Exception("The typed reference must observe the assignment to level.");
        }
    }
}
