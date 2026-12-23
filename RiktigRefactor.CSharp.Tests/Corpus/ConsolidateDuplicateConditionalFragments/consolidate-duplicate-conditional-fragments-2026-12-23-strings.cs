// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
using System;
using System.Collections.Generic;

class P
{
    static void T(object? o) => Console.WriteLine(o);

    static void Main()
    {
        Run(true); Run(false);
    }
    static void Run(bool c)
    {

        int x = 1;
        /*@a*/if (c)
        {
            x++;
            T(@"a
            b
  c" + x);
        }
        else
        {
            x--;
            T(@"a
            b
  c" + x);
        }
        /*@b*/if (c)
        {
            x++;
            T("""
                a
                  b
                """ + x);
        }
        else
        {
            x--;
            T("""
                a
                  b
                """ + x);
        }
        /*@d*/if (c)
        {
            x++;
            T("""
                a
                  b
                """ + x);
        }
        else
        {
                    x--;
                    T("""
                        a
                          b
                        """ + x);
        }
            /*@e*/if (c)
            {
                x++;
                T($$"""
                    a{{x}}
                      {b}
                    """ + x);
            }
            else
            {
                x--;
                T($$"""
                    a{{x}}
                      {b}
                    """ + x);
            }
        /*@f*/if (c)
        {
            x++;
            T($@"a
       {x
          +
   1}
            b" + @"c
        d" + $"{
x
            }");
        }
        else
        {
            x--;
            T($@"a
       {x
          +
   1}
            b" + @"c
        d" + $"{
x
            }");
        }
        /*@g*/if (c)
        {
            x++;
            T($"{ @"q
            r" }{x}");
        }
        else
        {
            x--;
            T($"{ @"q
            r" }{x}");
        }
        /*@h*/if (c)
        {
            x++;
            T($"""
                a{ @"q
            r" + $@"s
            t{x}
            u" }
                b
                """);
        }
        else
        {
            x--;
            T($"""
                a{ @"q
            r" + $@"s
            t{x}
            u" }
                b
                """);
        }
        /*@i*/if (c)
        {
            x++;
            T("""
			tab
			""" + x);
        }
        else
        {
            x--;
            T("""
			tab
			""" + x);
        }
        /*@j*/if (c)
        {
            x++;
            T(@"a
"); T(@"z
            w");
        }
        else
        {
            x--;
            T(@"a
"); T(@"z
            w");
        }
        /*@k*/if (c)
        {
            x++;
            foreach (var s in new[] { @"m
            n", """
                o
                """ })
            {
                T(s + @"
            k");
            }
        }
        else
        {
            x--;
            foreach (var s in new[] { @"m
            n", """
                o
                """ })
            {
                T(s + @"
            k");
            }
        }
        /*@l*/if (c)
        {
            x++;
            T("u8".Length + @"
            "u8.Length + """
                 r
                """u8.Length);
        }
        else
        {
            x--;
            T("u8".Length + @"
            "u8.Length + """
                 r
                """u8.Length);
        }
        /*@m*/if (c)
        {
            x++;
            T('\'' + @"\
            " + "\"" + @"""
            """);
        }
        else
        {
            x--;
            T('\'' + @"\
            " + "\"" + @"""
            """);
        }
        T("end");
    }
}
