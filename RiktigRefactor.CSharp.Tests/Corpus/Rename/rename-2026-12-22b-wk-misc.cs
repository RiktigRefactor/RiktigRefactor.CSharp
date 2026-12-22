// ATTACK a Ish
// ATTACK b InterpolatedStringHandlerAttribute
// ATTACK c ConditionalAttribute
// ATTACK d Cond
// ATTACK e EnumeratorCancellationAttribute
// ATTACK f Opt
// ATTACK g Dpv
// ATTACK h SkipLocalsInitAttribute
// ATTACK i ITup
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.All)] class /*@a*/InterpolatedStringHandlerAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] class /*@b*/Ish2 : Attribute { }
    [AttributeUsage(AttributeTargets.All)] class /*@e*/Ec2 : Attribute { }
    [AttributeUsage(AttributeTargets.All)] class /*@h*/Sli2 : Attribute { }
    interface /*@i*/ITuple { int Length { get; } object? this[int i] { get; } }
}
namespace System.Runtime.InteropServices
{
    [AttributeUsage(AttributeTargets.All)] class /*@f*/OptionalAttribute : Attribute { }
    [AttributeUsage(AttributeTargets.All)] class /*@g*/DefaultParameterValueAttribute : Attribute { public DefaultParameterValueAttribute(object o) { } }
}
namespace System.Diagnostics
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] class /*@c*/Cond2 : Attribute { public Cond2(string s) { } }
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)] class /*@d*/ConditionalAttribute : Attribute { public ConditionalAttribute(string s) { } }
}
[System.Runtime.CompilerServices.InterpolatedStringHandler]
struct H1 { public H1(int a, int b) { } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
[System.Runtime.CompilerServices.Ish2]
struct H2 { public H2(int a, int b) { } public void AppendLiteral(string s) { } public void AppendFormatted<T>(T t) { } }
class Tup : System.Runtime.CompilerServices.ITuple { public int Length => 2; public object? this[int i] => i; }
class P
{
    static void L(H1 h) => Console.WriteLine("H1"); static void L(string s) => Console.WriteLine("string");
    static void L2(H2 h) => Console.WriteLine("H2"); static void L2(string s) => Console.WriteLine("string");
    [System.Diagnostics.Cond2("NOPE")] static void C1() => Console.WriteLine("C1");
    [System.Diagnostics.Conditional("NOPE")] static void C2() => Console.WriteLine("C2");
    static async IAsyncEnumerable<int> It([System.Runtime.CompilerServices.Ec2] CancellationToken t = default) { await Task.Yield(); yield return t.CanBeCanceled ? 1 : 0; }
    static int Op([System.Runtime.InteropServices.Optional, System.Runtime.InteropServices.DefaultParameterValue(5)] int x) => x;
    static async Task Run()
    {
        var cts = new CancellationTokenSource();
        await foreach (var x in It().WithCancellation(cts.Token)) Console.WriteLine(x);
    }
    static void Main()
    {
        L($"x{1}"); L2($"x{1}"); C1(); C2(); Run().Wait();
        Console.WriteLine(Op(3));
        object o = new Tup();
        Console.WriteLine(o is (0, 1));
    }
}
