// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
[Flags] enum Fl : byte { A = 1, B = 2 }
class P { static void Main() { Fl f = Fl.A; byte raw = 200; /*[sel*/f |= Fl.B; raw += 100; var g = f & ~Fl.A; char ch = 'a'; ch++; short s = (short)(raw << 9);/*]sel*/ Console.WriteLine(f + " " + raw + " " + g + ch + s); } }
