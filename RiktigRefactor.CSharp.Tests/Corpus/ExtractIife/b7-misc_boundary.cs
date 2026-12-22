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
class Tm { public static Tm operator +(Tm a, Tm b) { Console.WriteLine("+"); return a; } public static implicit operator Tm(int i) { Console.WriteLine("conv"); return new Tm(); } public static implicit operator string(Tm t) => "tm"; }
class P {
    static dynamic GetDyn() => 5; static object GetObj() => 5;
    static (int a, int b) GetT() => (1, 2);
    static T Id<T>(T v) => v;
    static void Take(long l) => Console.WriteLine("long"); static void Take(int i) => Console.WriteLine("int"); static void Take(object o) => Console.WriteLine("obj");
    static void Take2(Tm t) => Console.WriteLine("Tm"); static void Take2(string s) => Console.WriteLine("string");
    static void Main() {
        int i = 1; short sh = 2; byte by = 3; Tm tm = new(); char ch = 'a'; float fl = 0.1f; double db = 0.1; decimal dc = 1.5m; uint ui = 4; int? ni = null;
        var v1 = /*[a*/GetDyn()/*]a*/; Console.WriteLine(v1 + 1);
        dynamic v2 = /*[b*/GetObj()/*]b*/; Console.WriteLine(v2 + 1);
        var v3 = /*[c*/GetT()/*]c*/; Console.WriteLine(v3.a);
        Take(/*[d*/sh + by/*]d*/); Take(/*[e*/i + 1L/*]e*/); Take(/*[f*/ch + ch/*]f*/); Take(/*[g*/Id(sh)/*]g*/); Take(/*[h*/-ui/*]h*/); Take(/*[i*/ni ?? sh/*]i*/);
        Tm v4 = /*[j*/tm + i/*]j*/;
        Take2(/*[k*/tm + tm/*]k*/);
        var v5 = /*[l*/fl * fl/*]l*/ + db; Console.WriteLine(v5);
        double v6 = /*[m*/fl * 3/*]m*/; Console.WriteLine(v6);
        var v7 = /*[n*/i / 2 * dc/*]n*/; Console.WriteLine(v7);
        long v8 = /*[o*/i << 40/*]o*/; Console.WriteLine(v8);
        var v9 = /*[p*/(short)(sh + sh)/*]p*/; Console.WriteLine(v9.GetType());
        var v10 = /*[q*/~by/*]q*/; Console.WriteLine(v10);
        var v11 = /*[r*/ch++ + 0/*]r*/;
        object v12 = /*[s*/i == 1 ? sh : by/*]s*/; Console.WriteLine(v12.GetType());
        var v13 = /*[t*/ni + sh/*]t*/; Console.WriteLine(v13 == null);
        var v14 = /*[u*/ni is null ? "n" : "v"/*]u*/; Console.WriteLine(v14);
        IComparable v15 = /*[v*/i + i/*]v*/; Console.WriteLine(v15.GetType());
        var v16 = /*[w*/(i, sh) == (sh, i)/*]w*/; Console.WriteLine(v16);
        var v17 = /*[x*/Id<object>(i)/*]x*/; Console.WriteLine(v17.GetType());
        var v18 = /*[y*/new[] { i, sh }/*]y*/; Console.WriteLine(v18.GetType());
        var v19 = /*[z*/i.ToString() + sh.CompareTo(by) + ch.Equals('a')/*]z*/; Console.WriteLine(v19);
        string v20 = /*[aa*/tm + tm/*]aa*/; Console.WriteLine(v20);
        var v21 = /*[ab*/(float)db == fl/*]ab*/; Console.WriteLine(v21);
        var v22 = /*[ac*/db * 3 == 0.30000000000000004/*]ac*/; Console.WriteLine(v22);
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
