// ATTACK sel Extracted
using System;
struct Meters { public double V; public static implicit operator Meters(double d) { Console.WriteLine("conv " + d); return new Meters { V = d }; } public static implicit operator double(Meters m) { Console.WriteLine("back " + m.V); return m.V; } }
class P { static void Main() { Meters m = 1.0; double d = 0; /*[sel*/m = 2.5; d = m; m = d + 1;/*]sel*/ Console.WriteLine(m.V + " " + d); } }
