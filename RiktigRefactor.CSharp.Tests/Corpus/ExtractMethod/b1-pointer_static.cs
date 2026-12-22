// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
unsafe class P {
    static int* sp;
    static void Bump() { (*sp)++; }
    static void Main() { int a = 0; sp = &a; /*[sel*/Bump(); int b = a;/*]sel*/ Console.WriteLine(b); }
}
