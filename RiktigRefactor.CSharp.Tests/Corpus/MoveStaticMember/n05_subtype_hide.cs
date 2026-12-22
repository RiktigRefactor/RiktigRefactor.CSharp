// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T
// ATTACK 5 TI
using System;
using static Other;
static class Other { public static string Us() => "Other.Us"; public static string Fn(int x) => "Other.Fn(int)"; }
class S {
    public static string /*@1*/Mm() => "S.Mm";
    public static string /*@2*/Us() => "S.Us";
    public static string /*@3*/Fn(long x) => "S.Fn(long)";
    public static string /*@4*/Hd() => "S.Hd";
    public static string /*@5*/If() => "S.If";
}
class T { }
interface TI { }
class Outer { public static string Mm() => "Outer.Mm"; public static string If() => "Outer.If";
    public class E : T { public string Go() => Mm(); }
    public class EI : TI { public string Go() => If(); } }
class E2 : T { public string Go() => Us(); public string Go3() => Fn(1); }
class E4 : T { public static string Hd() => "E4.Hd"; public string Go() => Hd() + E4.Hd(); }
static class Program { static void Main() {
    Console.WriteLine(new Outer.E().Go() + S.Mm()); Console.WriteLine(new E2().Go() + S.Us()); Console.WriteLine(new E2().Go3() + S.Fn(1)); Console.WriteLine(new E4().Go() + S.Hd());
    Console.WriteLine(new Outer.EI().Go() + S.If()); } }
