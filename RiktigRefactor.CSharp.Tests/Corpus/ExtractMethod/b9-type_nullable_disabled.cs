// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
#nullable disable
class P { static string Get() => null; static void Main() { var s = Get(); /*[sel*/int n = (s?.Length ?? -1); var s2 = s;/*]sel*/ Console.WriteLine(n + (s2 ?? "z")); } }
