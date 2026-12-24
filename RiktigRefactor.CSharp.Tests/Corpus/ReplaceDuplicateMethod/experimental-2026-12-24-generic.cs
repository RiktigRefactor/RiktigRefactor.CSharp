// ATTACK a kept
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static string /*@kept*/A<T>(T x) => typeof(T).Name;
    static string /*@a*/B<U>(U x) => typeof(U).Name;
    static void Main()
    {
        Console.WriteLine(B<object>("s") + B("s") + A(1));
    }
}
