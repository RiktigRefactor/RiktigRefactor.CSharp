// ATTACK a50 -
// ATTACK a51 -
// ATTACK a52 -
// ATTACK a53 -
// ATTACK a54 -
// ATTACK a55 -
// ATTACK a56 -
// ATTACK a57 -
// ATTACK a58 -
// ATTACK a59 -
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
/*@a50*/if (X.c("a") == true) { if (!!X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
checked { /*@a51*/if (X.c("a")) { if (X.c("b")) X.s(); } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
unsafe { /*@a52*/if (X.c("a")) { if (X.c("b")) X.s(); } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
lock (X.L) /*@a53*/if (X.c("a")) { if (X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
try { /*@a54*/if (X.c("a")) { if (X.c("b")) X.s(); } } finally { X.t(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
foreach (var z in "ab") /*@a55*/if (X.c("a")) { if (X.c("b")) X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
switch (X.i) { case 0: /*@a56*/if (X.c("a")) { if (X.c("b")) X.s(); } break; default: if (X.c("a")) if (X.c("b")) X.s(); break; }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
{ /*@a57*/if (X.c("a")) { if (X.c("b")) X.s(); } }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
Action f = () => { /*@a58*/if (X.c("a")) { if (X.c("b")) X.s(); } }; f();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
void L() { /*@a59*/if (X.c("a")) { if (X.c("b")) X.s(); } } L();
X.t();
}


    }
}
