// ATTACK sel -
// ATTACK w -
// ATTACK t -
class C(int n) {
    public int Get() => /*[sel*/Bump() + n/*]sel*/;
    int Bump() { n += 10; return 0; }
    public void W() { /*[w*/n++; Show();/*]w*/ Show(); }
    void Show() => Console.WriteLine(n);
    public void T() { try { /*[t*/n = 99; Thrower();/*]t*/ } catch { } Show(); }
    static void Thrower() => throw new Exception("x");
}
class P { static void Main() { var c = new C(1); Console.WriteLine(c.Get()); c.W(); c.T(); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
