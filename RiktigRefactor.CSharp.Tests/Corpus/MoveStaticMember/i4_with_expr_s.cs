// ATTACK 1 T
using System;
using System.Runtime.CompilerServices;
static class L { public const int K = 5; public const string KS = "a"; public static int Log(string s) { Console.WriteLine(s); return 1; } }
enum En { A, B }
struct Foo { public static implicit operator Foo(int x) { Console.WriteLine("conv-int"); return default; } public static implicit operator Foo(string? x) { Console.WriteLine("conv-str"); return default; }
   public static implicit operator Foo(En x) { Console.WriteLine("conv-en"); return default; } public static implicit operator Foo(char x) { Console.WriteLine("conv-char"); return default; }
   public static implicit operator Foo(long x) { Console.WriteLine("conv-long"); return default; } public static implicit operator Foo(bool x) { Console.WriteLine("conv-bool"); return default; } }
class Cls { public static implicit operator Cls(int x) { Console.WriteLine("conv-cls"); return new Cls(); } }
struct Bar { public Bar() { Console.WriteLine("Bar ctor"); } }
[InterpolatedStringHandler] struct Hand { public Hand(int a, int b) { Console.WriteLine("Hand ctor"); } public void AppendLiteral(string s) { Console.WriteLine("Hand lit"); } }

static class S {
    public const int ConstK = 5;
    public static int Init = 1;
    public static Bar Oth = default(Bar) with { };
    public static int /*@1*/Zz = 7;
}
static class T { public static int Y = 1; public static int Oth2 = 3; }
static class Program { static void Touch<X>(X x) { } static void Main() {
    Console.WriteLine("start"); Touch(S.Zz); Console.WriteLine("mid"); Console.WriteLine(T.Y); Console.WriteLine("mid2"); Console.WriteLine(S.Init); Console.WriteLine("end"); } }
