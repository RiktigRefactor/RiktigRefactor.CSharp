// ATTACK a Bar
// ATTACK b Baz
// ATTACK c Qux
// ATTACK d Zap
using System; using System.Linq; using System.Collections.Generic;
class C { public string /*@a*/Foo() => "foo"; public string /*@b*/Two() => "two"; public string /*@c*/Three() => "three"; public string /*@d*/Four => "four"; }
static class Lib { public static List<dynamic> All() => new() { new C() }; public static (dynamic a, int b) Pair() => (new C(), 1); }
class P { static void Main() { var l = Lib.All(); Console.WriteLine(l[0].Foo()); foreach (var x in l) Console.WriteLine(x.Two()); Console.WriteLine(string.Join(",", l.Select(x => x.Three()))); var t = Lib.Pair(); Console.WriteLine(t.a.Four); } }
