// ATTACK a -
// ATTACK b -
// ATTACK c -
class P {
    static void Main() {
        int a = 4;
        List<int> l = /*[a*/[with(capacity: a), 1, 2]/*]a*/; Console.WriteLine(l.Capacity);
        /*[b*/List<int> m = [with(capacity: a), 3];/*]b*/ Console.WriteLine(m.Capacity);
        var c = /*[c*/Sum([with(capacity: a), a, a])/*]c*/; Console.WriteLine(c);
    }
    static int Sum(List<int> xs) => xs.Sum() + xs.Capacity;
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
