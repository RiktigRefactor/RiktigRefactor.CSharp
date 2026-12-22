// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int await = 1; int var = 2; int dynamic = 3; int field = 4; int value = 5; int yield = 6; int async = 7; int nameof = 8; int record = 9; int scoped = 10; int file = 11; int required = 12;
   var b = /*[sel*/await + var + dynamic + field + value + yield + async + nameof + record + scoped + file + required/*]sel*/; Console.WriteLine(b); } }
