// ATTACK sel -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
class P {
    static void Main() {
        int n = 1;
        int Bump() { n += 10; return 0; }
        int Get() => /*[sel*/Bump() + n/*]sel*/;
        Console.WriteLine(Get());
        int r = /*[b*/Bump() + n/*]b*/;
        Console.WriteLine(r);
        Action show = () => Console.WriteLine(n);
        /*[c*/n++; show();/*]c*/
        show();
        int m = 5;
        void ShowM() => Console.WriteLine(m);
        /*[d*/m++; ShowM();/*]d*/
        int k = 0;
        /*[e*/k++; ShowK();/*]e*/
        void ShowK() => Console.WriteLine(k);
        Func<int> g = null!;
        int z = 0;
        for (int i = 0; i < 2; i++) { /*[f*/z++; Console.WriteLine(g?.Invoke());/*]f*/ g = () => z; }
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
