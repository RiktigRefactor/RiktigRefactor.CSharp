// ATTACK a .cctor
// ATTACK b value__
// ATTACK c Invoke
using System;
class P { static void /*@a*/F() { } enum E { /*@b*/A = 3 } delegate int D(); static int /*@c*/G() => 2; static void Main() { F(); Console.WriteLine((int)E.A); D d = G; Console.WriteLine(d()); } }
