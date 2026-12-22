// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue; int b = 1;
    checked { int F(int x, int y) { return /*[sel*/x + y/*]sel*/; }
    try { Console.WriteLine(F(a, b)); } catch (OverflowException) { Console.WriteLine("ovf"); } } } }
