// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        /*@a*/if (true)
        {
            var unused = 0;
            Console.WriteLine(@"a
              b" + unused);
        }
        /*@b*/if (true)
        {
            Console.WriteLine(@"a
              b");
            Console.WriteLine("""
                raw
                  text
                """);
            Console.WriteLine($"""
                raw {1 +
                2}
                """);
        }
    }
}
