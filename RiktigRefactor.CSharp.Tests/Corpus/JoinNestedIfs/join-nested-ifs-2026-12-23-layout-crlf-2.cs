// ATTACK a20 -
// ATTACK a21 -
// ATTACK a22 -
// ATTACK a23 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a27 -
// ATTACK a28 -
// ATTACK a29 -
using System;
static class X
{
    public static int i; public static object L = new object();
    public static bool Yes() => Environment.TickCount64 != -5;
    public static bool No() => !Yes();
    public static bool c(string n) { bool v = n == "a" ? (i & 1) != 0 : (i & 2) != 0; Console.Write(n + "=" + v + " "); return v; }
    public static void s() { Console.Write("S "); }
    public static void t() { Console.WriteLine("t"); }
}
class P
{
    static void Main()
    {
for (X.i = 0; X.i < 4; X.i++)
{
if (!X.c("a")) X.t(); else /*@a20*/if (X.c("a")) { if (X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a21*/if (X.c("a"))
    if (X.c("b"))
    {
        X.s();
    }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
if (X.Yes()) /*@a22*/if (X.c("a")) { if (X.c("b")) X.s(); } else X.t();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
if (X.Yes()) { /*@a23*/if (X.c("a")) if (X.c("b")) X.s(); } else X.t();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
do /*@a24*/if (X.c("a")) { if (X.c("b")) X.s(); } while (X.No());
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
if (X.Yes()) /*@a25*/if (X.c("a")) if (X.c("b")) X.s(); else X.t();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
if (X.Yes()) if (X.Yes()) /*@a26*/if (X.c("a")) { if (X.c("b")) X.s(); } else X.t(); else X.t();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a27*/if (X.c("a")) { if (X.c("b")) if (X.Yes()) X.s(); else X.t(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a28*/if (X.c("a")) { if (X.c("b")) { if (X.Yes()) X.s(); } else X.t(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a29*/if (X.c("a")) { if (X.c("b")) X.s(); } else X.t();
X.t();
}


    }
}
