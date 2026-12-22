// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 1_2 TS
// ATTACK 1_3 TB
// ATTACK 4 T
// ATTACK 5 T
using System;
interface I { static virtual string Name() => "default"; static virtual string Prop => "default-prop"; static virtual event Action Ev { add { Console.WriteLine("default-add"); } remove { } }
   static virtual string Wide(object o) => "default-wide"; static virtual string Hid() => "default-hid"; }
class TB { } class T : TB, I { } struct TS : I { } class D : TB, I { } class E : T { } class F : T, I { }
static class S {
    public static string /*@1_2*//*@1_3*//*@1*/Name() => "moved";
    public static string /*@2*/Prop => "moved-prop";
    public static event Action /*@3*/Ev { add { Console.WriteLine("moved-add"); } remove { } }
    public static string /*@4*/Wide(object o) => "moved-wide";
    internal static string /*@5*/Hid() => "moved-hid";
}
static class Program {
    static string Call<X>() where X : I => X.Name() + " " + X.Prop + " " + X.Wide("") + " " + X.Hid();
    static void Sub<X>() where X : I { X.Ev += () => { }; }
    static void Main() { Console.WriteLine(Call<T>()); Console.WriteLine(Call<TS>()); Console.WriteLine(Call<D>()); Console.WriteLine(Call<E>()); Console.WriteLine(Call<F>()); Sub<T>(); Sub<F>();
      Console.WriteLine(S.Name() + S.Prop + S.Wide(1) + S.Hid()); S.Ev += () => { }; } }
