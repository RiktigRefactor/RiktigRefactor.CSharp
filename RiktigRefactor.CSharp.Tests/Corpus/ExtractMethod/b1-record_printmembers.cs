// ATTACK sel PrintMembers
using System;
using System.Collections.Generic;
using System.Linq;
sealed record R(int A) {
    public bool Check() { var sb = new System.Text.StringBuilder(); bool b = /*[sel*/sb.Length == A/*]sel*/; return b; }
}
class P { static void Main() { var r = new R(0); Console.WriteLine(r.Check()); Console.WriteLine(r.ToString()); } }
