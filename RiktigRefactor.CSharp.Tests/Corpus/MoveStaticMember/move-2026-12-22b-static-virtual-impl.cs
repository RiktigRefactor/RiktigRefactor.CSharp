// ATTACK a Q
// ATTACK b Q2
// ATTACK c Q3
// ATTACK d Q4
using System;
interface I { static virtual string Name() => "I"; }
interface IP { static virtual string Prop => "IP"; }
class P
{
    public static string /*@a*/Name() => "P";
    public static string /*@d*/Prop => "PP";
}
class P2 { public static string /*@b*/Name() => "P2"; }
class P3 { public static string /*@c*/Name() => "P3"; }
class Q : I { }
class Q2 { }
class D2 : Q2, I { }
struct Q3 : I { }
class Q4 { }
class D4 : Q4, IP { }
class Prog
{
    static string Get<T>() where T : I => T.Name();
    static string GetP<T>() where T : IP => T.Prop;
    static void Main() { Console.WriteLine(Get<Q>() + Get<D2>() + Get<Q3>() + GetP<D4>() + P.Name() + P2.Name() + P3.Name() + P.Prop); }
}
