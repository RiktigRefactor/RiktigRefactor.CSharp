// ATTACK a N2
// ATTACK b Inner
// ATTACK c System
// ATTACK d Linq
using System;
using System.Collections.Generic;
using System.Linq;
namespace /*@a*/N1
{
    static class Y
    {
        public static IEnumerable<int> Select(this int[] src, Func<int, int> f) { yield return -1; }
        public static IEnumerable<int> Where(this int[] src, Func<int, bool> f) { yield return -2; }
    }
}
namespace N2.Inner { class Z { } }
namespace N2./*@b*/Other
{
    static class Y2
    {
        public static IEnumerable<int> OrderBy(this int[] src, Func<int, int> f) { yield return -3; }
    }
}
namespace /*@c*/Sys { namespace /*@d*/Lnq { class Q { } } }
namespace N2.Inner
{
    class P
    {
        static void Main()
        {
            var xs = new[] { 3, 1, 2 };
            Console.WriteLine(string.Join(",", from x in xs select x * 2));
            Console.WriteLine(string.Join(",", from x in xs where x > 1 select x));
            Console.WriteLine(string.Join(",", from x in xs orderby x select x));
        }
    }
}
