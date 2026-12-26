// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
class P
{
    static void Main()
    {
        int v = 3;
        /*@a*/if (true)
        {
            var s = $"""
                a {v
                   + 1}
                  b
                """;
            Console.WriteLine("[" + s + "]");
        }
        /*@b*/if (1 == 1)
        {
            var s = $@"x
                {v}
              y {(v > 1 ? @"in
                 ner" : "")}
            ";
            Console.WriteLine("[" + s + "]");
        }
        /*@c*/if (true)
        {
            Console.WriteLine("""
                q
                  r
                """ + @"
                z");
        }
        /*@d*/if (false) { } else
        {
            Console.WriteLine($$"""
                {{v}} {
                    }
                """ + $"{v /* c
                  c2 */ + 1}");
        }
        /*@e*/if (true)
            Console.WriteLine(@"m
                n" +
                $@"o
                {v
                }p");
        /*@f*/if ("a" == "a")
        {
            /* c1
               c2 */ Console.WriteLine($"""
            {v}
              w
            """);
        }
    }
}
