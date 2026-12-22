// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
class P
{
    static int g;
    static int Bump() { g += 10; return g; }
    static int Show(string n, int v) { Console.WriteLine(n + "=" + v); return v; }
    static int Add(int a, int b, int c) => a + b + c;
    static void Main()
    {
        int x = 1;
        Console.WriteLine(Add(x, /*[a*/x + g/*]a*/, x = 5));
        Console.WriteLine(Add(x++, /*[b*/x * 2/*]b*/, x++));
        Console.WriteLine(Add(Bump(), /*[c*/g + x/*]c*/, Bump()));
        int[] arr = { 1, 2, 3 };
        int i = 0;
        arr[i++] = /*[d*/arr[i] + i/*]d*/;
        Console.WriteLine(string.Join(",", arr));
        x = Show("l", x) + /*[e*/Show("m", x + 1) * Show("r", g)/*]e*/;
        Console.WriteLine(x);
        Console.WriteLine(/*[f*/(x = 3) + x/*]f*/ + x);
    }
}
