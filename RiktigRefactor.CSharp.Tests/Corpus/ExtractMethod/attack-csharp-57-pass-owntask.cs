// ATTACK a Extracted
// ATTACK b Extracted
using System;
using System.Runtime.CompilerServices;
using Tasks = System.Threading.Tasks;
class Task { public static string Name => "my Task"; }
class Task<T> { public T? Value; }
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static async Tasks.Task<int> Get(int v) { await Tasks.Task.Yield(); return v; }
    static async Tasks.Task A()
    {
        /*[a*/var v = await Get(1);
        L(v + Task.Name);/*]a*/
        /*[b*/await Tasks.Task.Yield();
        L("b");/*]b*/
    }
    static void Main() => A().GetAwaiter().GetResult();
}
