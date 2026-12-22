// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
struct S { public int x; public void Inc() => x++; public S Me => this; }
class Box { public S s; S[] a = new S[1]; public ref S R => ref s; public ref S this[int i] => ref a[i]; public S V => a[0]; }
delegate ref S RefDel();
class P
{
    static Box box = new Box();
    static ref S Get() => ref box.s;
    static void Show(in S s, Action a) { a(); Console.WriteLine(s.x); }
    static void Main()
    {
        /*[a*/box.R/*]a*/.Inc();
        /*[b*/box[0]/*]b*/.Inc();
        /*[c*/(box.s)/*]c*/.Inc();
        /*[d*/box.s!/*]d*/.Inc();
        bool t = true;
        /*[e*/(t ? ref box.s : ref box[0])/*]e*/.Inc();
        RefDel del = Get;
        /*[f*/del()/*]f*/.Inc();
        var d = new Dictionary<int, S>(); d[1] = default;
        /*[g*/CollectionsMarshal.GetValueRefOrNullRef(d, 1)/*]g*/.Inc();
        Show(/*[h*/Get()/*]h*/, () => box.s.x = 50);
        (S s1, int n) tup = default;
        /*[i*/tup.s1/*]i*/.Inc();
        Show(/*[j*/box.R/*]j*/, () => box.s.x = 60);
        Console.WriteLine(box.s.x + " " + box.V.x + " " + d[1].x + " " + tup.s1.x);
    }
}
