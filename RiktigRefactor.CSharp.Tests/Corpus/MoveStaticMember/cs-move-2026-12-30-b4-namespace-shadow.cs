// ATTACK a A.B.Q
// ATTACK b A.B.Q
using System;
using System.Text;
class P { public static string /*@a*/F() => new StringBuilder("x").Append(System.Math.Max(1, 2)).ToString(); public static Type /*@b*/G() => typeof(System.Text.Encoding); static void Main() { Console.WriteLine(F() + G()); } }
namespace A.B { class Q { } namespace System { class Foo { } } class StringBuilder { public StringBuilder(string s) { } public StringBuilder Append(object i) => this; public override string ToString() => "bad"; } }
