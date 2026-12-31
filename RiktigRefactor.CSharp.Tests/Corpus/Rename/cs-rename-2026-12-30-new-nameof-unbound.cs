// ATTACK a T
using System;
using System.Collections.Generic;
class C<T> { public int /*@a*/V; } class P { static void Main() { Console.WriteLine(nameof(C<>.V).Length > 0); throw new Exception(nameof(C<>)); } }
