// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
struct M
{
    public int v;
    public void Inc() => v++;
    public int P => v++;
    public override string ToString() => "M" + v++;
    public override int GetHashCode() => v++;
    public override bool Equals(object? o) { v++; return false; }
    public void Deconstruct(out int a, out int b) { a = v++; b = 0; }
}
class P
{
    static void Main()
    {
        M? n = new M();
        Console.WriteLine(/*[a*/n.ToString()/*]a*/);
        Console.WriteLine(/*[b*/n.GetHashCode()/*]b*/);
        Console.WriteLine(/*[c*/n.Equals(3)/*]c*/);
        /*[d*/n.ToString();/*]d*/
        Console.WriteLine(n.Value.v);
        M m = new M();
        Console.WriteLine(/*[e*/m is { P: 0 }/*]e*/);
        Console.WriteLine(/*[f*/m is (1, 0)/*]f*/);
        Console.WriteLine(/*[g*/m switch { { P: 5 } => "five", _ => "other" }/*]g*/);
        /*[h*/if (m is { P: > 100 }) Console.WriteLine("big");/*]h*/
        Console.WriteLine(m.v);
    }
}
