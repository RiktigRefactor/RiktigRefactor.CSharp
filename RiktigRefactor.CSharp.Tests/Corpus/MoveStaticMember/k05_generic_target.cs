// ATTACK 1 G
// ATTACK 1_2 Out.In
// ATTACK 2 Out.In
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
using System;
static class S { public static Func<int> /*@1_2*//*@1*/Lam() => () => 1; public static int /*@2*/Fld = 1; }
class G<A> { }
class Out<A> { public static class In { } }
class GS<A> { public static string /*@3*/NoT() => "NoT"; public static string /*@4*/UsesT() => typeof(A).Name; public static int /*@5*/Cnt; public const int /*@6*/Kg = 3;
   public static string Use() => NoT() + UsesT() + Cnt + Kg; }
class T { }
static class Program { static void Main() { Console.WriteLine(ReferenceEquals(S.Lam(), S.Lam())); Console.WriteLine(S.Fld);
   GS<int>.Cnt++; Console.WriteLine(GS<int>.NoT() + GS<string>.NoT() + GS<int>.UsesT() + GS<string>.Cnt + GS<int>.Kg + GS<long>.Use()); } }
