// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P { static void Main() { int é = 1; int e\u0301 = 5; int b = /*[sel*/é + e\u0301/*]sel*/; Console.WriteLine(b); } }
