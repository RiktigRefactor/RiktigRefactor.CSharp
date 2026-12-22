// ATTACK a Q
// ATTACK b Q
// ATTACK c N.Q2
using System;
class OuterP
{
    public class P
    {
        public static int Rate = 2;
        public static int /*@a*/A() => Rate + 1;
        public static int /*@b*/B() => P.Rate + 1;
        public static int /*@c*/C() => Rate + 2;
    }
}
class Q { }
namespace N { class Q2 { } }
class Prog { static void Main() { Console.WriteLine(OuterP.P.A() + OuterP.P.B() + OuterP.P.C()); } }
