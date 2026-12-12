using System;

class Program
{
    static void Main()
    {
        var step = 1;
        /*[*/step = 2;
        Console.WriteLine("stepping");/*]*/
#if TRACE_STEPS
        Console.WriteLine(step);
#endif
    }
}
