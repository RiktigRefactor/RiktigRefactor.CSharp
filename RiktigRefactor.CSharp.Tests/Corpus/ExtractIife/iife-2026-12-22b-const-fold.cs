// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
using System;
class P
{
    const string K = "a";
    static void Main()
    {
        Console.WriteLine(object.ReferenceEquals(/*[a*/"a"/*]a*/ + "b", "ab"));
        Console.WriteLine(object.ReferenceEquals(/*[b*/K/*]b*/ + "b", "ab"));
        Console.WriteLine(object.ReferenceEquals($"{/*[c*/"a"/*]c*/}b", "ab"));
        Console.WriteLine(object.ReferenceEquals(/*[d*/nameof(K)/*]d*/ + "b", "Kb"));
        Console.WriteLine(object.ReferenceEquals(/*[e*/"a" + "b"/*]e*/, "ab"));
        Console.WriteLine(object.ReferenceEquals(/*[f*/$"{K}b"/*]f*/, "ab"));
        Console.WriteLine(object.ReferenceEquals("x" + /*[g*/("a" + "b")/*]g*/, "xab"));
        Console.WriteLine(unchecked((int)/*[h*/1e20/*]h*/));
        Console.WriteLine(unchecked((uint)/*[i*/-1.5/*]i*/));
        Console.WriteLine(unchecked((long)/*[j*/1e30/*]j*/));
        Console.WriteLine(unchecked((byte)/*[k*/300.7/*]k*/));
        Console.WriteLine(unchecked((int)/*[l*/float.PositiveInfinity/*]l*/));
        Console.WriteLine(unchecked((int)/*[m*/double.NaN/*]m*/));
    }
}
