// ATTACK a Limit
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class Base { public int Limit = 1; }
class Derived : Base { public int Twice(int n) => n * /*[a*/5/*]a*/; public object Probe() { dynamic self = this; try { return self.Limit; } catch (Exception e) { return e.GetType().Name; } } }
class P
{
    static void Main() { Console.WriteLine(new Derived().Probe()); Console.WriteLine(new Derived().Twice(2)); }
}
