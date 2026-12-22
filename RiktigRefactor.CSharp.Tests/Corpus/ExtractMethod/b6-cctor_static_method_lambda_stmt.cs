// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
class Z { public static int V; static Z() { Start(); } static void Start() { var t = Task.Run(() => { int x = 3; /*[sel*/Console.WriteLine(x * 2);/*]sel*/ }); t.Wait(5000); Console.WriteLine(t.IsCompleted); } }
class P { static void Main() { Console.WriteLine(Z.V); } }
