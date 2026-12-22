// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static string File([CallerFilePath] string f = "") => System.IO.Path.GetFileName(f);
    static void Main() { 
        /*[sel*/Console.WriteLine(File());/*]sel*/
#line 100 "other.cs"
        Console.WriteLine(File());
    }
#line default
}
