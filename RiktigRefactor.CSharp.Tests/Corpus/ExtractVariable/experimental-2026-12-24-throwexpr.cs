// ATTACK a value
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static Exception Make() => new Exception("m");
    static void Main()
    {
        try
        {
            throw /*[a*/Make()/*]a*/;
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
