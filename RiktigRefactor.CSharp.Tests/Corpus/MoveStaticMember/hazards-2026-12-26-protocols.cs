// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
using System;
class S { public static T /*@a*/Parse(string s) => new T(); public static void /*@b*/Dispose() => Console.WriteLine("D"); public static T /*@c*/op_Addition(T a, T b) => a; public static implicit operator int(S s) => 1; public static T /*@d*/Create(ReadOnlySpan<int> x) => new T(); }
class T { public override string ToString() => "T"; }
class P { static void Main() { Console.WriteLine(S.Parse("")); S.Dispose(); dynamic t = new T(); try { Console.WriteLine(t + t); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(S.op_Addition(new T(), null)); } }
