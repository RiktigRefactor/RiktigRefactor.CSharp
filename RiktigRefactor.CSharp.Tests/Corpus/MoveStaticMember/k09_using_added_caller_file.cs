// ATTACK 1 B.T
// ATTACK 2 B.T
//// FILE A.cs
using System;
using System.Collections.Generic;
public class Coll { }
namespace A {
    public static class S {
        public static string /*@1*/Named(this Coll c) => "A.Named";
        public static string /*@2*/Plain(Coll c) => "A.Plain";
    }
}
namespace B {
    public static class T { }
    public static class X {
        public static IEnumerator<int> GetEnumerator(this Coll c) { yield return 1; }
        public static void Deconstruct(this Coll o, out int a, out int b) { a = 1; b = 1; }
        public static string Other(this Coll c) => "B.Other";
    }
}
namespace F { public static class Fallback {
        public static IEnumerator<int> GetEnumerator(this object c) { yield return 9; }
        public static void Deconstruct(this object o, out int a, out int b) { a = 9; b = 9; }
        public static string Other(this object c) => "F.Other"; } }
//// FILE C.cs
using System;
using A;
using F;
static class Program { static void Main() { var c = new Coll(); Console.WriteLine(c.Named() + S.Plain(c)); int s = 0; foreach (var x in c) s += x; var (a, b) = c; Console.WriteLine(s + "/" + a + b); } }
