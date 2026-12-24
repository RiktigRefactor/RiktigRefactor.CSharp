// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static int Side(int v) { Console.WriteLine("side" + v); return v; }

    static void Main()
    {
        string s = null;
        try { s.IndexOf(/*[a*/Side(1).ToString()/*]a*/); } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
    }
}
