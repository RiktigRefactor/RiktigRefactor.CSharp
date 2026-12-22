// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
class P { static void Main() {
    /*[sel*/int c = 1; Action g = () => c++;/*]sel*/
    g(); Console.WriteLine(c); } }
