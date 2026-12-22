// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Z { public static int V; static Z() { var t = A(); t.Wait(5000); Console.WriteLine(t.IsCompleted); }
   static async Task A() { await Task.Delay(10).ConfigureAwait(false); int x = 3; int y = /*[sel*/x * 2/*]sel*/; Console.WriteLine(y); } }
class P { static void Main() { Console.WriteLine(Z.V); } }
