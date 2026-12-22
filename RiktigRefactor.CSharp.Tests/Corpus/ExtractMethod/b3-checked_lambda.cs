// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue; int b = 1;
    Func<int> f = checked(() => /*[sel*/a + b/*]sel*/);
    try { Console.WriteLine(f()); } catch (OverflowException) { Console.WriteLine("ovf"); } } }
