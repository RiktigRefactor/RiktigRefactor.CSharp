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
struct V { public int x; public void operator +=(int k) { x += k; Console.WriteLine("inst+="); } public static V operator +(V a, int k) => new V { x = a.x + k }; 
  public void operator ++() { x++; } }
class K { public int x; public void operator +=(int k) { x += k; } public static K operator +(K a, int k) => new K { x = a.x + k }; }
class P {
    static int F() { Console.WriteLine("F"); return 1; }
    static int[] arr = new int[2]; static int idx;
    static int[] GA() { Console.WriteLine("GA"); return arr; }
    static void Main() {
        var v = new V(); var k = new K(); var k0 = k;
        /*[a*/v += 2;/*]a*/ Console.WriteLine(v.x);
        /*[b*/k += 2;/*]b*/ Console.WriteLine(k.x + " " + ReferenceEquals(k, k0));
        /*[c*/v++;/*]c*/ Console.WriteLine(v.x);
        v += /*[d*/F()/*]d*/; Console.WriteLine(v.x);
        GA()[/*[e*/F()/*]e*/] += /*[f*/F()/*]f*/; Console.WriteLine(arr[1]);
        /*[g*/GA()/*]g*/[F()] += F();
        int x = 1;
        x += /*[h*/x++ + F()/*]h*/; Console.WriteLine(x);
        x = x + /*[i*/(x = 10)/*]i*/; Console.WriteLine(x);
        /*[j*/x += x++;/*]j*/ Console.WriteLine(x);
        string? s = null;
        s ??= /*[k*/F().ToString()/*]k*/; s ??= /*[l*/F().ToString()/*]l*/; Console.WriteLine(s);
        var r = x > 0 || /*[m*/F() > 0/*]m*/; var r2 = x > 0 ? 1 : /*[n*/F()/*]n*/; var r3 = s?.Substring(/*[o*/F()/*]o*/);
        /*[p*/var r4 = x > 0 || F() > 0;/*]p*/
        int y = 0;
        var r5 = x < 0 && /*[q*/(y = 5) > 0/*]q*/; Console.WriteLine(y);
        checked { try { int big = int.MaxValue; var z = /*[r*/big + x/*]r*/; } catch (OverflowException) { Console.WriteLine("ovf1"); } }
        try { int big = int.MaxValue; var z = checked(/*[s*/big + x/*]s*/); } catch (OverflowException) { Console.WriteLine("ovf2"); }
        try { int big = int.MaxValue; /*[t*/var z = checked(big + x); Console.WriteLine(unchecked(big + x) < 0);/*]t*/ } catch (OverflowException) { Console.WriteLine("ovf3"); }
        checked { int big = int.MaxValue; var z = unchecked(/*[u*/big + x/*]u*/); Console.WriteLine(z < 0); }
        unchecked { int big = int.MaxValue; var z = /*[v*/big + x/*]v*/; Console.WriteLine(z < 0); }
        checked { try { int big = int.MaxValue; /*[w*/big++;/*]w*/ } catch (OverflowException) { Console.WriteLine("ovf4"); } }
        checked { try { long big = long.MaxValue; var z = /*[x*/(int)big/*]x*/; } catch (OverflowException) { Console.WriteLine("ovf5"); } }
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
