// ATTACK a Bar --allow-name-text-changes
using System;
using System.Runtime.CompilerServices;
class Z { public static int /*@a*/Foo; }
class C { [IndexerName(nameof(Z.Foo))] public int this[int i] => i; }
class P { static void Main() { dynamic d = new C(); Console.WriteLine(d[3]); Console.WriteLine(typeof(C).GetProperties()[0].Name.Length); } }
