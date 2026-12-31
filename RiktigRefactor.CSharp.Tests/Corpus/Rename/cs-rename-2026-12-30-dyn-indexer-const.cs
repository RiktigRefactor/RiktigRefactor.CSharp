// ATTACK a Bar
using System;
using System.Runtime.CompilerServices;
class C { public const string /*@a*/N = "Foo"; [IndexerName(N)] public int this[int i] => i; }
class P { static void Main() { dynamic d = new C(); Console.WriteLine(d[3] + C.N); } }
