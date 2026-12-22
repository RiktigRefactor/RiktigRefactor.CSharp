// ATTACK sel Fo‌o
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class C { static string Foo(long x) => "long"; public static int M(int x) { int y = /*[sel*/x + 1/*]sel*/; return y; } public static string Run() => Foo(1); }
class P { static void Main() { Console.WriteLine(C.M(1) + C.Run()); } }
