// ATTACK a Q
using System; using System.Threading; using System.Runtime.CompilerServices;
class P
{
    public static bool /*@a*/F() { return L(); [MethodImpl(MethodImplOptions.Synchronized)] static bool L() => Monitor.IsEntered(typeof(P)); }
    static void Main() { Console.WriteLine(F()); }
}
class Q { }
