// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static void Main() { int x = 1; int L(int x) { int y = /*[sel*/x * 10/*]sel*/; return y; } Console.WriteLine(L(5) + x); } }
