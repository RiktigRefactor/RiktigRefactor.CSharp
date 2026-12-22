// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { int x = 100; static int y = 200;
  void M() { int r = 0; { int x = 1; /*[sel*/r = x + this.x + y;/*]sel*/ } { int y = 5; /*[*/ /*]*/ r += y + P.y; } Console.WriteLine(r); } static void Main() { new P().M(); } }
