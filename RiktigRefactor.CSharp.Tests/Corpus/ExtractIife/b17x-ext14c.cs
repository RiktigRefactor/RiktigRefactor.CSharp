// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK k -
// ATTACK m -
static class E {
    extension(ref int i) {
        public void Add(int v) { i += v; }
        public int Len { get => i; set => i = value; }
    }
    extension(ref long l) { public void Twice() { l *= 2; } }
}
class P {
    static void Thrower() => throw new Exception();
    static void Main() {
        int i = 0; long l = 1;
        /*[d*/i.Len += 4;/*]d*/ Console.WriteLine(i);
        /*[e*/(i.Len, l) = (50, 60);/*]e*/ Console.WriteLine(i);
        try { /*[f*/l.Twice(); Thrower();/*]f*/ } catch { Console.WriteLine(l); }
        /*[g*/l.Twice(); l++;/*]g*/ Console.WriteLine(l);
        /*[h*/l.Twice(); Console.WriteLine(l);/*]h*/ Console.WriteLine(l);
        Action<int> act = n => { /*[k*/n.Add(5);/*]k*/ Console.WriteLine(n); }; act(1);
        for (int z = 0; z < 2; z++) { /*[m*/l.Twice();/*]m*/ } Console.WriteLine(l);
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
