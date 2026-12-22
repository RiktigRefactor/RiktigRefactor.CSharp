// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class C {
    int field = 100;
    public int X { get { return /*[sel*/field + 1/*]sel*/; } set { field = value; } }
    public int Raw => this.@field;
}
class P { static void Main() { var c = new C(); c.X = 5; Console.WriteLine(c.X + " " + c.Raw); } }
