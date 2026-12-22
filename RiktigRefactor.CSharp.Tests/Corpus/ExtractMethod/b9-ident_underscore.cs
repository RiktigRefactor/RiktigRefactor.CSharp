// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int _ = 5; int __ = 6; var b = /*[sel*/_ + __/*]sel*/; Console.WriteLine(b); } }
