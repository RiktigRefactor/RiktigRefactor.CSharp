// ATTACK a _
// ATTACK b _
// ATTACK c _
using System;
class P { static int /*@a*/F; static bool T(out int i) { i = 4; return true; } static void Main() { _ = T(out _); T(out int /*@b*/q); Console.WriteLine(q); foreach (var /*@c*/z in new[] { 1 }) { _ = 5; Console.WriteLine(z); } Console.WriteLine(F); F = 2; Console.WriteLine(F); } }
