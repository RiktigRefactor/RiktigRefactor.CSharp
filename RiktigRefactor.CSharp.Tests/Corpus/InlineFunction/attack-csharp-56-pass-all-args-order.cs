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
    static int Say(int v) { L("say " + v); return v; }
    static void Main()
    {
        var first = /*@a*/Area(2, 3);
        L(first);
        {
            var o = Area(height: Say(1), width: Say(2));
            L(o);
        }
    }
}

