// ATTACK 1 B.T
// ATTACK 2 B.T
// ATTACK 3 B.T
//// FILE A.cs
using System;
using System.Collections.Generic;
using A;
public class Coll { }
namespace A {
    public class Widget { public string Name => "A.Widget"; }
    public static class X {
        public static string Named(this Coll c) => "A.Named";
        public static IEnumerator<int> GetEnumerator(this Coll c) { yield return 1; }
        public static void Deconstruct(this Coll o, out int a, out int b) { a = 1; b = 1; }
    }
}
namespace F { public static class Fallback {
        public static IEnumerator<int> GetEnumerator(this object c) { yield return 9; }
        public static void Deconstruct(this object o, out int a, out int b) { a = 9; b = 9; } } }
static class S {
    public static string /*@1*/UsesExt(Coll c) => c.Named();
    public static string /*@2*/UsesType() => new Widget().Name;
    public static string /*@3*/UsesStatic(Coll c) => X.Named(c);
}
static class Program { static void Main() { var c = new Coll(); Console.WriteLine(S.UsesExt(c) + S.UsesType() + S.UsesStatic(c)); Console.WriteLine(B.T.Existing(c)); } }
//// FILE B.cs
using F;
namespace B {
    public static class T {
        public static string Existing(Coll c) { int s = 0; foreach (var x in c) s += x; var (a, b) = c; return s + "/" + a + b; }
    }
}
