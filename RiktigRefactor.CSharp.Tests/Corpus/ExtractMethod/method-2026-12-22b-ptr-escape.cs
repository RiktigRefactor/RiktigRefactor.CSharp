// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
using System;
unsafe class P
{
    static int* ptr;
    static void Clobber() { int* q = stackalloc int[64]; for (int i = 0; i < 64; i++) q[i] = -1; }
    static void Main()
    {
        /*[a*/int* p = stackalloc int[2]; p[0] = 42; ptr = p;/*]a*/
        Clobber(); Console.WriteLine(*ptr);
        /*[b*/int z = 43; ptr = &z;/*]b*/
        Clobber(); Console.WriteLine(*ptr);
        int[] arr = { 44 };
        /*[c*/fixed (int* q = arr) { ptr = q; Console.WriteLine(*ptr); }/*]c*/
    }
}
