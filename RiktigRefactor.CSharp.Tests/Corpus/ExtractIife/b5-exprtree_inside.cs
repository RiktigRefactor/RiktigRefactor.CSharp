// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System.Linq.Expressions;
class P {
    int x = 3;
    void Run() {
        int k = 5;
        /*[a*/Expression<Func<int>> e = () => x + k; Console.WriteLine(e.Compile()());/*]a*/
        /*[b*/Expression<Func<int>> e2 = () => x; Console.WriteLine(e2.Body.NodeType + " " + ((MemberExpression)e2.Body).Expression!.NodeType);/*]b*/
        var r = /*[c*/((Expression<Func<int>>)(() => x * 2)).Compile()()/*]c*/; Console.WriteLine(r);
        var r2 = /*[d*/new[] { 1, 2 }.AsQueryable().Where(v => v > x - 2).Count()/*]d*/; Console.WriteLine(r2);
        /*[e*/Expression<Func<int>> e3 = () => k; Console.WriteLine(e3.Body.NodeType + " " + ((MemberExpression)e3.Body).Expression!.NodeType);/*]e*/
        /*[f*/Expression<Func<P>> e4 = () => this; Console.WriteLine(e4.Body.NodeType);/*]f*/
    }
    static void Main() => new P().Run();
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
