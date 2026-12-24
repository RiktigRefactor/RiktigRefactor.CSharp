// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
using System;
class P
{
    static void T(string s) => Console.WriteLine("<" + s + ">");
    static void Run(bool c, int n)
    {
if (c)
{
T("1t");
}
else
{
T("1e");
}
                /*@a*/T($"""
                    v={n}
                      w={
                    n + 1
                      }
                    """);
                if (c)
                {
                    T("2t");
                }
                else
                {
                    T("2e");
                }
    /*@b*/T($$"""
        v={{n}} {x}
      """);
if (c)
{
	T("3t");
}
else
{
        T("3e");
}
                /*@c*/T("""
                  plain
                    more
                  """ + $@"a{n
                    }b
                c{n:0
                0}" + @"
                verb");
        if (c)
        {
                            T("4t");
        }
        else
        {
            T("4e");
        }
            /*@d*/T($"""
            {n}{"""
              inner
              """}
               tail
            """ + $"{n
            }" + """
               u8
               """u8.Length);
    }
    static void Main() { Run(true, 1); Run(false, 2); }
}
