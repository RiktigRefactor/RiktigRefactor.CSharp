// ATTACK a with
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class P { static int /*@a*/F(int capacity) => capacity * 2; static void Main() { List<int> l = [F(3)]; Console.WriteLine(l.Count + " " + string.Join(",", l)); } }
