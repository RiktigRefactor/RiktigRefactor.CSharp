// ATTACK a GetAwaiter
// ATTACK b IsCompleted
// ATTACK c GetResult
// ATTACK d OnCompleted
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
struct Aw : INotifyCompletion
{
    public bool IsCompleted => true;
    public int GetResult() => 1;
    public void OnCompleted(Action a) => a();
}
struct Aw2 : INotifyCompletion
{
    public bool /*@b*/Done => true;
    public bool IsCompleted => true;
    public int /*@c*/Result2() => 5;
    public int GetResult() => 2;
    public void /*@d*/Later(Action a) => a();
    public void OnCompleted(Action a) => a();
}
class Thing
{
    public Aw2 /*@a*/Wait() => default;
}
static class Ext
{
    public static Aw GetAwaiter(this Thing t) => default;
}
class P
{
    static async Task<int> Run() => await new Thing();
    static void Main() { Console.WriteLine(Run().Result); }
}
