// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static dynamic F(int x) => x;
    static void Main()
    {
        Console.WriteLine(/*@a*/F(5));
    }
}
