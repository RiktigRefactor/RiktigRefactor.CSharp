// ATTACK a with
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class P { static void Main() { Func<int, int> /*@a*/f = x => x; List<int> l = [f(3)]; Console.WriteLine(l.Count); List<Func<int, int>> k = [f]; Console.WriteLine(k.Count); } }
