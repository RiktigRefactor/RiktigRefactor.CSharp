// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System; using System.Threading; using System.Runtime.CompilerServices;
class P
{
    const MethodImplOptions O = (MethodImplOptions)32;
    public static bool /*@a*/F { [MethodImpl((MethodImplOptions)32)] get => Monitor.IsEntered(typeof(P)); }
    [MethodImpl(32)] public static bool /*@b*/G() => Monitor.IsEntered(typeof(P));
    [method: MethodImplAttribute(MethodImplOptions.NoInlining | MethodImplOptions.Synchronized)] public static bool /*@c*/H() => Monitor.IsEntered(typeof(P));
    static void Main() { Console.WriteLine(F + " " + G() + " " + H()); }
}
class Q { }
