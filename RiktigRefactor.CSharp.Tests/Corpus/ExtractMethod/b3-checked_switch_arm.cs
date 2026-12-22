// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() { int a = int.MaxValue;
    try { int r = checked(a switch { > 0 => /*[sel*/a * 2/*]sel*/, _ => 0 }); Console.WriteLine(r); } catch (OverflowException) { Console.WriteLine("ovf"); } } }
