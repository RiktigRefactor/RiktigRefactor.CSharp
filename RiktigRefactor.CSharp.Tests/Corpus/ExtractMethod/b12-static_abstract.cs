// ATTACK sel Extracted
using System;
interface IMk<T> where T : IMk<T> { static abstract T Make(int x); static virtual string Tag => "base"; int V { get; } }
struct A : IMk<A> { public int V { get; set; } public static A Make(int x) => new A { V = x }; public static string Tag => "A"; }
class P { static string Run<T>(int n) where T : IMk<T> { /*[sel*/var t = T.Make(n * 2); string s = T.Tag + t.V;/*]sel*/ return s; } static void Main() { Console.WriteLine(Run<A>(3)); } }
