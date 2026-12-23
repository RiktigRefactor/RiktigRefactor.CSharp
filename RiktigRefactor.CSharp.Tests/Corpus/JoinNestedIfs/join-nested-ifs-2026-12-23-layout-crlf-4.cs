// ATTACK a40 -
// ATTACK a41 -
// ATTACK a42 -
// ATTACK a43 -
// ATTACK a44 -
// ATTACK a45 -
// ATTACK a46 -
// ATTACK a47 -
// ATTACK a48 -
// ATTACK a49 -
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
/*@a40*/if (X.c("a")) { if (X.c("b"))
// c1
/* c2 */
{
// c3
X.s();
// c4
}
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a41*/if (X.c("a"))
{
    if (X.c("b"))
    {
        X.s();
    }
    // before close
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a42*/if (X.c("a"))
{
    // between
    if (X.c("b"))
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a43*/if (X.c("a")) // after outer header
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
/*@a44*/if (X.c("a") /* in outer */)
{
    if (X.c("b") /* in inner */)
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a45*/if (X.c("a"))
{
    if (X.c("b")
        // in inner
        )
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a46*/if /* k */ (X.c("a"))
{
    if /* k2 */ (X.c("b"))
    {
        X.s();
    }
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a47*/if (X.c("a"))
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
/*@a48*/if (X.c("a")) {
    if (X.c("b"))
        if (X.c("a"))
            X.s();
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a49*/if ((X.c("a"))) { if ((X.c("b"))) X.s(); }
X.t();
}


    }
}
