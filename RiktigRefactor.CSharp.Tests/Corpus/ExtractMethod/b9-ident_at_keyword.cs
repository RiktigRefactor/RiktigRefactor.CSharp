// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int @class = 1; int @int = 2; string @string = "s"; var b = /*[sel*/@class + @int + @string/*]sel*/; Console.WriteLine(b); } }
