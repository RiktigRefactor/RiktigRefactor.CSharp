// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
// ATTACK 8 T
// ATTACK 9 T
using System;
using System.Collections.Generic;
static class S {
    public static int Rate = 3;
    public static string /*@1*/NullCond(Box? b) { b?.V = Rate; return b?.V.ToString() ?? "null"; }
    public static string /*@2*/Span() { ReadOnlySpan<int> s = [1, 2, Rate]; return First(s); }
    static string First(ReadOnlySpan<int> s) => "span" + s[2]; static string First(int[] s) => "array";
    public static string /*@3*/LamMod() { var f = (ref int x, out int y) => { y = x + Rate; }; int a = 1; f(ref a, out var b); return b.ToString(); }
    public static string /*@4*/NameofGen() => nameof(List<>) + nameof(Rate);
    public static int /*@5*/Semi { get => field + Rate; set; } = 1;
    public static string /*@6*/Params(params ReadOnlySpan<int> xs) => "params" + xs.Length + Rate;
    public static string /*@7*/Lock() { var l = new System.Threading.Lock(); lock (l) { return "locked" + Rate; } }
    public static string /*@8*/Esc() => "\e[0m".Length + "" + Rate;
    public static string /*@9*/Sw(object o) => o switch { int and > 0 => "pos", string { Length: > 2 } s => s + Rate, _ => "other" + Rate };
}
class Box { public int V; }
static class T { static string First(ReadOnlySpan<int> s) => "T.span"; static string First(int[] s) => "T.array"; public static int Rate = 99; }
static class Program { static void Main() {
    Console.WriteLine(S.NullCond(new Box()) + S.NullCond(null) + S.Span() + S.LamMod() + S.NameofGen() + S.Semi + S.Params(1, 2) + S.Lock() + S.Esc() + S.Sw("abc") + S.Sw(5) + S.Sw(-1)); } }
