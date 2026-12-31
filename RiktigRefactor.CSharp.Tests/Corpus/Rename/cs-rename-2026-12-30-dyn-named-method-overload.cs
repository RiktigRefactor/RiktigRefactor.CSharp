// ATTACK a b
using System;
class P { static void F(int /*@a*/a) => Console.WriteLine("int"); static void F(object b) => Console.WriteLine("obj"); static void Main() { dynamic d = 1; F(b: d); } }
