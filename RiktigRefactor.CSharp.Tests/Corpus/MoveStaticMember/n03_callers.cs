// ATTACK 1 Tgt.T
// ATTACK 2 Tgt.T
// ATTACK 3 Tgt.T
// ATTACK 4 Tgt.T
using System;
using static Src.S;
using A = Src.S;
namespace Src { public class S {
    public static string /*@1*/Mm(int x) => "Mm" + x;
    public static int /*@2*/Fld = 1;
    public const string /*@3*/Kk = "k";
    public static event Action? /*@4*/Ev { add { Console.WriteLine("add"); } remove { Console.WriteLine("remove"); } }
    public static string Local() => Mm(1) + Fld + Kk; }
  public class D : S { public static string Go() => Mm(2) + D.Mm(3) + Fld + D.Fld + Kk; } }
namespace Tgt { public static class T { } }
[Obsolete(A.Kk + Kk + Src.S.Kk)] class Attr { }
static class Program { static void Main() {
    Console.WriteLine(Mm(4)); Console.WriteLine(A.Mm(5)); Console.WriteLine(global::Src.S.Mm(6)); Console.WriteLine(Src.D.Mm(7)); Console.WriteLine(Src.S.Local()); Console.WriteLine(Src.D.Go());
    Func<int, string> f = Mm; Console.WriteLine(f(8)); Func<int, string> g = A.Mm; Console.WriteLine(g(9)); Console.WriteLine(nameof(Mm) + nameof(A.Mm) + nameof(Src.S.Mm));
    Fld++; A.Fld += 2; ref int r = ref Src.S.Fld; r *= 2; Console.WriteLine(Fld); Console.WriteLine($"{Fld,3}|{A.Fld:D2}|{Kk}");
    Ev += Main2; A.Ev -= Main2; Src.D.Ev += Main2;
    switch ("k") { case Kk: Console.WriteLine("case"); break; } Console.WriteLine("x" is A.Kk);
    Console.WriteLine(Src.S
        . /* c */ Mm /* d */ (10)); Console.WriteLine(Src.S.Mm(Src.S.Mm(1).Length)); Console.WriteLine(A.Mm(1)?.Length); unsafe { fixed (int* p = &A.Fld) Console.WriteLine(*p); }
    }
    static void Main2() { } }
