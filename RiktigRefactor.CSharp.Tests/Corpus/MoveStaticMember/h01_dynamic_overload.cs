// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
using System;
static class S {
    public static string /*@1*/Ov(int x) => "int"; public static string Ov(object x) => "object";
    public static string /*@2*/Ob(object x) => "S.Ob";
    public static string /*@3*/Gen<X>(X x) => typeof(X).Name;
    public static string Tw(int x) => "Tw-int"; public static string /*@4*/Tw(string x) => "Tw-string";
}
static class T { public static string Ob(int x) => "T.Ob(int)"; public static string Zed() { dynamic d = 5; return Ob(d); } }
static class Program { static void Main() {
    dynamic d = 5; Console.WriteLine(S.Ov(d)); Console.WriteLine(S.Ov(5)); Console.WriteLine(T.Zed()); Console.WriteLine(S.Ob(d)); Console.WriteLine(S.Gen(d));
    dynamic e = "s"; Console.WriteLine(S.Tw(e)); Console.WriteLine(S.Tw(d)); } }
