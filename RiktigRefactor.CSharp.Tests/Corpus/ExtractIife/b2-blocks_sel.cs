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
// ATTACK p -
// ATTACK q -
// ATTACK r -
// ATTACK s -
// ATTACK t -
// ATTACK u -
// ATTACK v -
// ATTACK w -
// ATTACK x -
// ATTACK y -
// ATTACK z -
// ATTACK aa -
// ATTACK ab -
// ATTACK ac -
// ATTACK ad -
// ATTACK ae -
// ATTACK af -
// ATTACK ag -
class P {
    static int x;
    static int F() { /*[a*/{ x++; }/*]a*/ return x; }
    static void G() /*[b*/{ x++; }/*]b*/
    static int Pr { get /*[c*/{ return 1; }/*]c*/ }
    static void Main() {
        try /*[d*/{ x++; }/*]d*/ finally /*[e*/{ x++; }/*]e*/
        Action a = () => /*[f*/{ x++; }/*]f*/;
        a(); F(); G();
        if (x > 0) /*[g*/x++;/*]g*/ else /*[h*/x--;/*]h*/
        if (x > 0) /*[i*/{ x++; }/*]i*/ else /*[j*/{ x--; }/*]j*/
        do /*[k*/{ x++; }/*]k*/ while (x < 0);
        checked /*[l*/{ x++; }/*]l*/
        switch (x) { /*[m*/case 1: x++; break;/*]m*/ default: /*[n*/x++;/*]n*/ break; }
        switch (x) { case 1: /*[o*/x++; x++;/*]o*/ break; default: /*[p*/x += 5; break;/*]p*/ }
        /*[q*/;/*]q*/
        /*[r*/L: x++;/*]r*/
        /*[s*/void Lf() { x++; }/*]s*/ Lf();
        for (/*[t*/int i = 0/*]t*/; i < 2; /*[u*/i++/*]u*/) /*[v*/x++;/*]v*/
        while (x < 100) /*[w*/x += 50;/*]w*/
        lock (typeof(P)) /*[x*/x++;/*]x*/
        using (/*[y*/var ms = new MemoryStream()/*]y*/) /*[z*/x++;/*]z*/
        /*[aa*/if (x > 0) { x++; }/*]aa*/
        /*[ab*/x++; x++/*]ab*/;
        /*[ac*/x++;/*]ac*/
        Console.WriteLine(x);
        unsafe /*[ad*/{ x++; }/*]ad*/
        foreach (var q in new[] { 1 }) /*[ae*/x += q;/*]ae*/
        if (x > 0) /*[af*/Console.WriteLine(x);/*]af*/
        else if (x < 0) /*[ag*/{ }/*]ag*/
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
