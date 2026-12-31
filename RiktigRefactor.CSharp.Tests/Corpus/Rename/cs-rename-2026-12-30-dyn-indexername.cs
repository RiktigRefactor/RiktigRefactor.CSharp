// ATTACK a Q
using System;
using System.Runtime.CompilerServices;
class C { [IndexerName("Foo")] public int this[int i] => i; public int /*@a*/R => 1; }
class P { static void Main() { dynamic d = new C(); Console.WriteLine(d[3]); } }
