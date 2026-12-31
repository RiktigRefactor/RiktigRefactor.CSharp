// ATTACK a N.Q
using System;
namespace N { class Q { class FormattableString { } } }
class P
{
    public static FormattableString /*@a*/Mk(int x) => $"v{x}";
    static void Main() { Console.WriteLine(Mk(2).Format); }
}
