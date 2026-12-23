// ATTACK a -
// ATTACK b -
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
static class H
{
    public static bool T(string s, bool r) { Console.WriteLine(s); return r; }
}
class FK
{
    public bool A { get; set { /*@a*/if (H.T("a", value) && H.T("b", field)) Console.WriteLine("s"); field = value; } }
    public bool B { get { /*@b*/if (H.T("c", field) && H.T("d", A)) Console.WriteLine("s"); return field; } set; }
}
static class Prog
{
    static void Main()
    {
        for (var m = 0; m < 4; m++)
        {
            bool p = (m & 1) != 0, q = (m & 2) != 0;
            var c = new FK(); c.A = p; c.A = q; c.B = p; _ = c.B;
        }
    }
}
