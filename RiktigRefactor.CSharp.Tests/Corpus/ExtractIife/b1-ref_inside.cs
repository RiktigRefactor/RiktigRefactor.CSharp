// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
// ATTACK o -
using System.Runtime.InteropServices;
class P {
    static unsafe void Main() {
        int a = 1; bool c = true; int b = 2;
        /*[a*/ref int r = ref a; r = 5;/*]a*/ Console.WriteLine(a);
        /*[b*/(c ? ref a : ref b) = 7;/*]b*/ Console.WriteLine(a);
        /*[c*/MemoryMarshal.CreateSpan(ref a, 1)[0] = 9;/*]c*/ Console.WriteLine(a);
        /*[d*/int* p = &a; *p = 11;/*]d*/ Console.WriteLine(a);
        /*[e*/var sp = new Span<int>(ref a); sp[0] = 13;/*]e*/ Console.WriteLine(a);
        /*[f*/var tr = __makeref(a); __refvalue(tr, int) = 15;/*]f*/ Console.WriteLine(a);
        /*[g*/(c ? ref a : ref b)++;/*]g*/ Console.WriteLine(a);
        /*[h*/Interlocked.Increment(ref a);/*]h*/ Console.WriteLine(a);
        /*[i*/foreach (ref var e in MemoryMarshal.CreateSpan(ref a, 1)) e = 17;/*]i*/ Console.WriteLine(a);
        /*[j*/(a, b) = (b, a);/*]j*/ Console.WriteLine(a + " " + b);
        /*[k*/a = b = 42;/*]k*/ Console.WriteLine(a + " " + b);
        int y = /*[l*/a++/*]l*/; Console.WriteLine(a + " " + y);
        int w = a + /*[m*/(a = 5)/*]m*/; Console.WriteLine(a + " " + w);
        int[] arr = new int[3]; int i = 0;
        arr[i] = /*[n*/i++/*]n*/; Console.WriteLine(arr[0] + " " + i);
        /*[o*/System.Runtime.CompilerServices.Unsafe.AsRef(in a) = 77;/*]o*/ Console.WriteLine(a);
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
