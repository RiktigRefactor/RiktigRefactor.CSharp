// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Z { public static int V; static Z() { var e = It().GetEnumerator(); var t = Task.Run(() => e.MoveNext()); t.Wait(5000); Console.WriteLine(t.IsCompleted); }
   static IEnumerable<int> It() { int x = 3; int y = /*[sel*/x * 2/*]sel*/; yield return y; } }
class P { static void Main() { Console.WriteLine(Z.V); } }
