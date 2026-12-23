// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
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
/*@a0*/if (X.c("a"))
{
    if (X.c("b"))
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a1*/if (X.c("a")) {
    if (X.c("b")) {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a2*/if (X.c("a")) { if (X.c("b")) { X.s(); } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a3*/if (X.c("a")) if (X.c("b")) X.s();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a4*/if (X.c("a"))
    if (X.c("b"))
        X.s();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a5*/if (X.c("a"))
    if (X.c("b")) // note
        X.s();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a6*/if (X.c("a"))
{
    if (X.c("b")) // note
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a7*/if (X.c("a"))
{
    if (X.c("b")) /* n */ X.s();
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a8*/if (X.c("a"))
{
    if (X.c("b"))
    { // note
        X.s();
    } // end inner
} // end outer
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a9*/if (X.c("a")) { if (X.c("b")) X.s(); } X.t();
X.t();
}


    }
}
