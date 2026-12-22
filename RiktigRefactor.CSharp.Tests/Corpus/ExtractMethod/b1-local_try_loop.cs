// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class P {
    static void MaybeThrow(int i) { if (i == 2) throw new Exception("boom"); }
    static void Main() { int a = 0; try { for (int i = 0; i < 5; i++) { /*[sel*/a += i; MaybeThrow(i); a += 100;/*]sel*/ } } catch (Exception e) { Console.WriteLine(e.Message); } Console.WriteLine(a); }
}
