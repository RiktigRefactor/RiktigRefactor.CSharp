// ATTACK a Deconstruct
using System;
class C { public void /*@a*/D(out int a, out int b) { a = 1; b = 2; } }
class P { static void Main() { var c = new C(); c.D(out var a, out _); Console.WriteLine(a); Console.WriteLine(c is ITup); Console.WriteLine((object)c is System.Runtime.CompilerServices.ITuple); } } interface ITup { }
