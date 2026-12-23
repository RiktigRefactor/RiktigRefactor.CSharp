// ATTACK a30 -
// ATTACK a31 -
// ATTACK a32 -
// ATTACK a33 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a36 -
// ATTACK a37 -
// ATTACK a38 -
// ATTACK a39 -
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
/*@a30*/if (X.c("a")) { if (X.c("b")) X.s(); else X.t(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a31*/if (X.c("a")) { ; if (X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a32*/if (X.c("a")) { if (X.c("b")) X.s(); ; }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a33*/if (X.c("a")) { { if (X.c("b")) X.s(); } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a34*/if (X.c("a")) { if (X.c("b")) X.s(); X.t(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a35*/if (X.c("a")) { L: if (X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a36*/if (X.c("a")) { if (X.c("b")) { } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a37*/if (X.c("a")) { if (X.c("b")) ; }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a38*/if (X.c("a")) if (X.c("b")) ;
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a39*/if (X.c("a")) { if (X.c("b")) X.s(); }// tight
X.t();
}


    }
}
