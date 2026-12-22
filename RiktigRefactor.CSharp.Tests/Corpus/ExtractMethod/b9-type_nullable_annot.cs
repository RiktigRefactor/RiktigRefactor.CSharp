// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
#nullable enable
class P { static string? Get() => null; static void Main() { var s = Get(); var arr = new[] { s }; int? k = null; /*[sel*/int n = (s?.Length ?? -1) + arr.Length + (k ?? 5); var s2 = s; var k2 = k;/*]sel*/ Console.WriteLine(n + (s2 ?? "z") + k2); } }
