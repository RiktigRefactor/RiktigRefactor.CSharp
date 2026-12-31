// ATTACK a Q --widen-accessibility
using System;
unsafe class Outer { const int K = 5; class D : P { public struct S { public fixed byte a[K]; } } static void Main() { Console.WriteLine(sizeof(D.S) + P.F()); } }
class P { const int K = 9; public static int /*@a*/F() => K; }
class Q { }
