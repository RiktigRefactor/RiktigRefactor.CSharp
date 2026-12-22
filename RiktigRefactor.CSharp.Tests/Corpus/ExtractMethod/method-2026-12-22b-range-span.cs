// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
using System.Collections.Immutable;
class P
{
    static void T(Func<object> f) { try { Console.WriteLine(f()); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); } }
    static void Main()
    {
        int[] arr = { 1, 2, 3 };
        T(() => arr.AsSpan()[/*[a*/3..1/*]a*/].Length);
        T(() => arr.AsMemory()[/*[b*/3..1/*]b*/].Length);
        T(() => new ArraySegment<int>(arr)[/*[c*/3..1/*]c*/].Count);
        T(() => ImmutableArray.Create(arr)[/*[d*/3..1/*]d*/].Length);
    }
}
