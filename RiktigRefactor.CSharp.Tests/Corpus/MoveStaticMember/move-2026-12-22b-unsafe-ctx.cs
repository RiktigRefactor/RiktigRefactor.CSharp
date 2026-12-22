// ATTACK a Q
// ATTACK b Q
using System;
unsafe class P
{
    public static int /*@a*/Deref(int* p) => *p;
    public static int /*@b*/Size => sizeof(S);
    struct S { int a; long b; }
    static void Main() { int x = 4; Console.WriteLine(Deref(&x) + Size); }
}
class Q { }
