// ATTACK a - --inline-all
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Diagnostics;
/// <summary>The program.</summary>
public class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int Area(int width, int height)
    {
        // multiply
        var area = width * height;
        return area;
    }
    [DebuggerDisplay("{Area(1, 2)}")] class Shown { }
    [Obsolete("Area")] static int Old() => 2;
    static void Main()
    {
        var first = /*@a*/Area(2, 3);
        L(first);
#pragma warning disable CS0618
        L(Old());
#pragma warning restore CS0618
    }
}

