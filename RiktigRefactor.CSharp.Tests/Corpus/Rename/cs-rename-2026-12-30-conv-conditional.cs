// ATTACK a Sym
using System;
using System.Diagnostics;
class P { const string /*@a*/K = "DEBUGX"; [Conditional(K)] static void F() => Console.WriteLine("f"); static void Main() { F(); Console.WriteLine(K); } }
