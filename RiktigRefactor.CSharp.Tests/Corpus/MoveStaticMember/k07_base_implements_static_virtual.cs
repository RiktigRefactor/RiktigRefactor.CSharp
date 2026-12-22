// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
using System;
interface I { static virtual string Name() => "default"; static virtual string Prop => "default-prop"; static abstract string Abs(); }
class B { public static string /*@1*/Name() => "B.Name"; public static string /*@2*/Prop => "B.Prop"; public static string /*@3*/Abs() => "B.Abs"; }
class D : B, I { }
class T { }
static class Program {
    static string Call<X>() where X : I => X.Name() + " " + X.Prop + " " + X.Abs();
    static void Main() { Console.WriteLine(Call<D>()); Console.WriteLine(B.Name() + B.Prop + B.Abs()); } }
