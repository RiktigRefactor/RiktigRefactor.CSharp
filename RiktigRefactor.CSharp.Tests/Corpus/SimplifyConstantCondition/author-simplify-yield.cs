// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static IEnumerable<int> Only() { Console.WriteLine("ran"); /*@a*/if (false) { yield return 1; } throw new InvalidOperationException("x"); }
    static IEnumerable<int> Break() { Console.WriteLine("ran"); /*@b*/if (false) yield break; throw new InvalidOperationException("x"); }
    static IEnumerable<int> Two() { /*@c*/if (false) { yield return 1; } yield return 2; }
    static IEnumerable<int> Nested() { Console.WriteLine("ran"); /*@d*/if (false) { yield return 1; } foreach (var x in In()) Console.WriteLine(x); throw new InvalidOperationException("x"); IEnumerable<int> In() { yield return 5; } }
    static IEnumerable<int> Inner() { yield return 3; /*@e*/if (false) { IEnumerable<int> In() { yield return 5; } In(); } }
    static void Try(Func<IEnumerable<int>> f) { try { var s = f(); Console.WriteLine("made"); foreach (var x in s) Console.WriteLine(x); } catch (InvalidOperationException) { Console.WriteLine("threw"); } }
    static void Main() { Try(Only); Try(Break); Try(Two); Try(Nested); Try(Inner); }
}
