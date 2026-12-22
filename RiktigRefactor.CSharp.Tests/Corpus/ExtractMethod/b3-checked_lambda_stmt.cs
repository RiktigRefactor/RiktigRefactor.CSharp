// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue; int b = 1;
    checked { Func<int> f = () => { int r = 0; /*[sel*/r = a + b;/*]sel*/ return r; };
    try { Console.WriteLine(f()); } catch (OverflowException) { Console.WriteLine("ovf"); } } } }
