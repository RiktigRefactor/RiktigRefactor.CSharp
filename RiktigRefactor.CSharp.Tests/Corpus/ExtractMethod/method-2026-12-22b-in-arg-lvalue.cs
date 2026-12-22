// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
using System;
using System.Runtime.CompilerServices;
struct S
{
    public int x;
    public void Inc() => x++;
    public int Prop => x++;
    public static int operator +(in S a, int b) { Unsafe.AsRef(in a).x += b; return a.x; }
}
class P
{
    static int[] arr = { 1, 2, 3 };
    static S fs;
    static S[] sa = new S[2];
    static void M(in int a, Action mutate) { mutate(); Console.WriteLine(a); }
    static void RR(ref readonly int a, Action mutate) { mutate(); Console.WriteLine(a); }
    static void Poke(in S s) => Unsafe.AsRef(in s).x += 5;
    static ref S GetRef() => ref sa[1];
    static void Main()
    {
        M(/*[a*/arr[0]/*]a*/, () => arr[0] = 9);
#pragma warning disable CS9192, CS9193, CS9195
        RR(/*[b*/arr[1]/*]b*/, () => arr[1] = 9);
#pragma warning restore
        /*[c*/sa[0]/*]c*/.Inc();
        Console.WriteLine(sa[0].x);
        /*[d*/fs/*]d*/.Inc();
        Console.WriteLine(fs.x);
        /*[e*/GetRef()/*]e*/.Inc();
        Console.WriteLine(sa[1].x);
        S loc = default;
        /*[f*/Poke(loc);/*]f*/
        Console.WriteLine(loc.x);
        Console.WriteLine(/*[g*/loc + 3/*]g*/);
        Console.WriteLine(loc.x);
        Console.WriteLine(/*[h*/loc/*]h*/.Prop);
        Console.WriteLine(loc.x);
        Poke(/*[i*/loc/*]i*/);
        Console.WriteLine(loc.x);
    }
}
