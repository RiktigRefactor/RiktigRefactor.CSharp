// ATTACK 1 B.T
// ATTACK 2 B.T
// ATTACK 3 B.T
// ATTACK 4 B.T
// ATTACK 5 B.T
// ATTACK 6 A.S2
// ATTACK 7 A.S2
// ATTACK 8 A.S3
// ATTACK 9 A.S3
using System;
using A;
public class Coll { public string Tag = "c"; }
namespace A {
    public static class S {
        extension(Coll c) {
            public string /*@1*/Inst() => "ext-inst";
            public static string /*@2*/Stat() => "ext-stat";
            public string /*@3*/Prop => "ext-prop";
            public static string /*@4*/SProp => "ext-sprop";
        }
        public static string /*@5*/Plain() => "plain";
        public static string /*@6*/Classic(this Coll c) => "classic";
        public static string /*@7*/Helper(Coll c) => "helper";
        public static string /*@8*/Wide(this object c) => "A.Wide(object)";
        public static string /*@9*/get_Dup(Coll c) => "get_Dup";
    }
    public static class S2 { extension(Coll c) { public string Classic2() => "S2"; public string Helper2 => c.Tag; } }
    public static class S3 { extension(Coll c) { public string Wide() => "S3.Wide-block"; public string Dup => "S3.Dup"; } public static string UseWide(Coll c) => c.Wide() + c.Dup; }
}
namespace B { public static class T { } }
static class Program { static void Main() { var c = new Coll();
    Console.WriteLine(c.Inst() + Coll.Stat() + c.Prop + Coll.SProp + S.Plain() + c.Classic() + S.Helper(c) + c.Wide() + S.Wide("s") + S.get_Dup(c) + S3.UseWide(c)); } }
