// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
using System;
class S { public static int V = Say(); static int Say() { Console.WriteLine("init S"); return 5; } }
class C { static int n; static C() { Console.WriteLine("cctor C"); n = 1; } int m; C(int q) { /*[a*/m = q + S.V; Console.WriteLine("ctor");/*]a*/ } public static C Mk() => new C(/*[b*/n + 1/*]b*/); public int Get() { Console.WriteLine("get"); return /*[c*/m + 2/*]c*/; } public static Func<int> L() => () => { Console.WriteLine("l"); return /*[d*/n * 3/*]d*/; }; }
class P { static void Main() { Console.WriteLine("start"); var c = C.Mk(); Console.WriteLine(c.Get() + C.L()()); } }
