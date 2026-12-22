// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
class P
{
    int f = 2;
    void M()
    {
        int x = 1;
        /*[a*/var s = @"line1
        line2
  line3" + f; x++;/*]a*/
        Console.WriteLine(s + x);
        /*[b*/var r = """
            raw
              text
            """ + f; x++;/*]b*/
        Console.WriteLine(r + x);
        /*[c*/var i = $@"a{f}
    b{x}
"; x++;/*]c*/
        Console.WriteLine(i + x);
        /*[d*/var j = $"""
          {f} x
            {x}
          """; f = 9;/*]d*/
        Console.WriteLine(j + f);
    }
    static void Main() { new P().M(); }
}
