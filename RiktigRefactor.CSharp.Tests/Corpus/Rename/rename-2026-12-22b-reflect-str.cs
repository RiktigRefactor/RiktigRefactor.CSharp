// ATTACK e Foo
using System;
using System.Reflection;
using System.Diagnostics;
namespace /*@f*/Ns
{
    [DebuggerDisplay("{fld} {Foo()}")]
    class /*@b*/Q
    {
        public int /*@c*/fld = 1;
        public int /*@d*/Prop => 2;
        public int /*@a*/Foo() => 3;
        public int /*@e*/Baz() => 4;
        public event Action? /*@g*/Ev;
        public static int /*@h*/Stat() => 9;
        public void Fire() => Ev?.Invoke();
    }
}
class P
{
    static void Main()
    {
        var q = new Ns.Q();
        Console.WriteLine(typeof(Ns.Q).GetMethod("Foo")!.Invoke(q, null));
        Console.WriteLine(Type.GetType("Ns.Q") != null);
        Console.WriteLine(typeof(Ns.Q).GetField("fld")!.GetValue(q));
        Console.WriteLine(typeof(Ns.Q).GetProperty("Prop")!.GetValue(q));
        Console.WriteLine(typeof(Ns.Q).GetEvent("Ev") != null);
        Console.WriteLine(Delegate.CreateDelegate(typeof(Func<int>), typeof(Ns.Q), "Stat").DynamicInvoke());
        Console.WriteLine(q.Baz());
    }
}
