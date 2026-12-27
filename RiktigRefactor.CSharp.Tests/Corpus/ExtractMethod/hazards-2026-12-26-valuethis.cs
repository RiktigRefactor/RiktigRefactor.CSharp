// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
using System;
struct S { int n; public S(int k) { n = k; } public int Go() { /*[a*/n += 2; int q = n;/*]a*/ Set(); return q + /*[b*/n * 2/*]b*/; } void Set() => this = new S(50); static int c; static S() { Console.WriteLine("cctor"); } public int Plain() { return /*[c*/n + 1/*]c*/; } public static int St() { Func<int> f = () => /*[d*/c + 1/*]d*/; return f(); } }
class P { static void Main() { var s = new S(1); Console.WriteLine(s.Go()); Console.WriteLine(s.Go()); Console.WriteLine(default(S).Plain()); Console.WriteLine(S.St()); } }
