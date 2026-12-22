// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static string File([CallerFilePath] string f = "") => System.IO.Path.GetFileName(f);
    static void Main() { 
#line 100 "other.cs"
        /*[sel*/Console.WriteLine(File());/*]sel*/
#line default
    }
}
