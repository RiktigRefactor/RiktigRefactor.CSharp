// ATTACK a Wait
// ATTACK b Done
// ATTACK c Res
// ATTACK d Later
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
struct Aw : INotifyCompletion
{
    public bool /*@b*/IsCompleted => true;
    public int /*@c*/GetResult() => 1;
    public void /*@d*/OnCompleted(Action a) => a();
}
class Base { }
class Thing : Base
{
    public Aw /*@a*/GetAwaiter() => default;
}
struct AwB : INotifyCompletion
{
    public bool IsCompleted => true;
    public int GetResult() => 7;
    public void OnCompleted(Action a) => a();
}
static class Ext
{
    public static AwB GetAwaiter(this Base t) => default;
}
class P
{
    static async Task<int> Run() => await new Thing();
    static void Main() { Console.WriteLine(Run().Result); }
}
