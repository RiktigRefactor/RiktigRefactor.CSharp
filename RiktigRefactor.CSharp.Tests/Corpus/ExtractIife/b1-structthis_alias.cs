// ATTACK sel -
// ATTACK s -
struct S {
    public int x;
    public int Get() => /*[sel*/P.Bump() + x/*]sel*/;
    public int Get2() { int r = 0; /*[s*/r = P.Bump() + x;/*]s*/ return r; }
}
class P {
    public static S s;
    public static int Bump() { s.x += 10; return 0; }
    static void Main() { Console.WriteLine(s.Get()); Console.WriteLine(s.Get2()); }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
