// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
// ATTACK a17 -
// ATTACK a18 -
// ATTACK a19 -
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
/*@a10*/if (X.c("a"))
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
/*@a11*/if(X.c("a")){if(X.c("b")){X.s();}}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a12*/if (X.c("a"))
{ if (X.c("b"))
  X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a13*/if (X.c("a")) {
    if (X.c("b"))
        X.s(); }
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a14*/if (X.c("a"))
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
/*@a15*/if (X.c("a")) if (X.c("b")) // note
 X.s();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a16*/if (X.c("a")) if (X.c("b")) /* n1 */ /* n2 */ // n3
 X.s();
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a17*/if (X.c("a"))
{
    if (X.c("b"))
        // note on own line
        X.s();
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a18*/if (X.c("a"))
{
    if (X.c("b")) X.s(); // tail
}
X.t();
}

for (X.i = 0; X.i < 4; X.i++)
{
/*@a19*/if
(
X.c("a")
)
{
if
(
X.c("b")
)
{
X.s();
}
}
X.t();
}


    }
}
