// ATTACK a scoped
// ATTACK b async
using System;
delegate void D(ref int x); class P { static void Main() { D d = (ref /*@a*/x) => x++; int i = 1; d(ref i); Console.WriteLine(i); Func<int, int> f = /*@b*/y => y + 1; Console.WriteLine(f(1)); } }
