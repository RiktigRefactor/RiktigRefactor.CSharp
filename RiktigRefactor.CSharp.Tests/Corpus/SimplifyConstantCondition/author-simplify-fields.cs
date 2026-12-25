// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    struct S(int x) { public int Get() { /*@a*/if (false) { return x; } return 1; } }
    struct T(int x) { public int Get() { /*@b*/if (false) { return x; } return x; } }
    struct U(int x) { int _y = x; public int Get() { /*@c*/if (false) { return x; } return _y; } }
    struct V { public int Q { get { /*@d*/if (false) { return field; } return 1; } set { } } }
    struct W { public int Q { get { /*@e*/if (false) { return field; } return field; } set => field = value; } }
    record struct R(int X) { public int Get() { /*@f*/if (false) { return X; } return 1; } }
    static void Main()
    {
        Console.WriteLine(new S(1).Equals(new S(2)));
        Console.WriteLine(new T(1).Equals(new T(2)));
        Console.WriteLine(new U(1).Equals(new U(2)));
        Console.WriteLine(System.Runtime.CompilerServices.Unsafe.SizeOf<S>() + " " + System.Runtime.CompilerServices.Unsafe.SizeOf<U>() + " " + System.Runtime.CompilerServices.Unsafe.SizeOf<V>() + " " + System.Runtime.CompilerServices.Unsafe.SizeOf<W>());
        Console.WriteLine(new R(1).Get() + new V().Q + new W().Q + new S(1).Get() + new T(1).Get());
    }
}
