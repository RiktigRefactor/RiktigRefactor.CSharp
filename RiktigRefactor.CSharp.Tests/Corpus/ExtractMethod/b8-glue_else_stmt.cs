// ATTACK sel Foo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static void elseFoo(int x) { Console.WriteLine("hijack"); } static void M(int x, bool c) { if (c) Console.WriteLine("then"); else/*[sel*/(x + 1).ToString().ToList().ForEach(Console.WriteLine);/*]sel*/ } static void Main() { M(5, true); M(6, false); } }
