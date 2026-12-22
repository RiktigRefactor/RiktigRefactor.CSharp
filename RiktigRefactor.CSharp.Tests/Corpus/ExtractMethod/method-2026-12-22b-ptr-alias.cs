// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
using System.Runtime.CompilerServices;
unsafe class P
{
    static int* ptr;
    static int Poke() { *ptr += 10; return 0; }
    static void Stash(ref int x) { ptr = (int*)Unsafe.AsPointer(ref x); }
    static void Main()
    {
        int x = 1;
        ptr = &x;
        Console.WriteLine(/*[a*/Poke() + x/*]a*/);
        /*[b*/x = 50; Poke();/*]b*/
        Console.WriteLine(x);
        int y = 2;
        Stash(ref y);
        Console.WriteLine(/*[c*/Poke() + y/*]c*/);
        /*[d*/y = 70; Poke();/*]d*/
        Console.WriteLine(y);
    }
}
