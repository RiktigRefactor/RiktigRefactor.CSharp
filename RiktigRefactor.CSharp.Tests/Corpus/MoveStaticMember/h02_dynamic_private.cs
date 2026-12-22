// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 T
// ATTACK 4 T --widen-accessibility
// ATTACK 5 T
// ATTACK 6 T
// ATTACK 7 T
using System;
class S {
    private int Secret() => 42;
    private int Hid => 7;
    private static string H(int x) => "H-int"; public static string H(object x) => "H-object";
    public static int /*@1*/Peek(dynamic d) => d.Secret();
    public static int /*@2*/Peek2(S s) { dynamic d = s; return d.Secret(); }
    public static int /*@3*/Peek3(S s) => ((dynamic)s).Hid;
    public static string /*@4*/Peek4(dynamic d) => H(d);
    public static string /*@5*/Peek5(object o) => S.H((dynamic)o);
    public static object /*@6*/Peek6(dynamic d) => d + 1;
    public static object /*@7*/Peek7(object o) { dynamic d = new Priv(); return d.V; }
    private class Priv { public int V = 3; }
}
static class T { }
static class Program { static void Main() {
    Console.WriteLine(S.Peek(new S())); Console.WriteLine(S.Peek2(new S())); Console.WriteLine(S.Peek3(new S()));
    Console.WriteLine(S.Peek4(5)); Console.WriteLine(S.Peek5(5)); Console.WriteLine(S.Peek6(5)); Console.WriteLine(S.Peek7(5)); } }
