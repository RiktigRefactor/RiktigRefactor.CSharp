using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Main()
    {
        var last = 0;
        for (var index = 0; index < 3; index++)
        {
            /*[*/Unsafe.SkipInit(out int left);
            if (index == 0)
            {
                left = 42;
            }/*]*/

            last = left;
        }

        if (last != 42)
        {
            throw new Exception("Expected the variable to keep its storage.");
        }
    }
}
