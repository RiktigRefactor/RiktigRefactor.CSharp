// ATTACK a N.Console --create-target
using System;
class P { static void Main() { N.Z.Go(); Console.WriteLine(N.R.K2()); } }
class Foo : Exception { public const int K = 5; public static int StK => 7; public override string ToString() => "global Foo"; }
class FooAttribute : Attribute { } class TgAttribute(Type t) : Attribute { public Type T = t; } interface IFoo { void M(); } struct FooS { int a, b; } class Lst<T> { } class H { public static string O(object o) => "o"; }
//// FILE Z.cs
namespace N { using Al = Foo; using static Foo; using System; class Z { public static void Go() { object o = new global::Foo(); Console.WriteLine(o is Foo); Console.WriteLine(o as Foo != null); try { _ = (Foo)o; } catch (InvalidCastException) { Console.WriteLine("ice"); }; } }
 }
//// FILE R.cs
namespace N { class R { public static int /*@a*/K2() => 1; } }
