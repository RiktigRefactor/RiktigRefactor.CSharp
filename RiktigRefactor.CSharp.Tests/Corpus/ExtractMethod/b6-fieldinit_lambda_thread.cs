// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Z { public static int V = Start(); static int Start() { var t = Task.Run(() => { int x = 3; int y = /*[sel*/x * 2/*]sel*/; Console.WriteLine(y); }); t.Wait(5000); Console.WriteLine(t.IsCompleted); return 1; } }
class P { static void Main() { Console.WriteLine(Z.V); } }
