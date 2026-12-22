// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue;
    try { checked { int r; { /*[sel*/r = a * 2;/*]sel*/ } Console.WriteLine(r); } } catch (OverflowException) { Console.WriteLine("ovf"); } } }
