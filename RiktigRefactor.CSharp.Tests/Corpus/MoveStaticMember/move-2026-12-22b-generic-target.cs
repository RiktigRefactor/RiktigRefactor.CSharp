// ATTACK a Q<T>
// ATTACK b Q<int>
// ATTACK c Q`1
// ATTACK d Q<>
// ATTACK e Outer<T>.Q
// ATTACK f Outer<int>.Q
// ATTACK g Outer`1.Q
// ATTACK h Outer`1+Q
// ATTACK i Outer.Q
// ATTACK j Q
// ATTACK k Q<T>
// ATTACK l Outer<T>.Q
using System;
class P
{
    public static int /*@a*/A(int x) => 2 * x;
    public static int /*@b*/B(int x) => 2 * x;
    public static int /*@c*/C(int x) => 2 * x;
    public static int /*@d*/D(int x) => 2 * x;
    public static int /*@e*/E(int x) => 2 * x;
    public static int /*@f*/F(int x) => 2 * x;
    public static int /*@g*/G(int x) => 2 * x;
    public static int /*@h*/H(int x) => 2 * x;
    public static int /*@i*/I(int x) => 2 * x;
    public static int /*@j*/J(int x) => 2 * x;
    public static int /*@k*/kf;
    public static int /*@l*/lf;
}
class Q<T> { public static string N() => typeof(T).Name; }
class Outer<T> { public class Q { } }
class Prog
{
    static void Main() { Console.WriteLine(P.A(1) + P.B(1) + P.C(1) + P.D(1) + P.E(1) + P.F(1) + P.G(1) + P.H(1) + P.I(1) + P.J(1) + P.kf + P.lf); }
}
