// ATTACK a GetAwaiter
// ATTACK b IsCompleted
// ATTACK c GetResult
// ATTACK d Wait
// ATTACK e Done
// ATTACK f Res
// ATTACK g OnCompleted
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Aw : INotifyCompletion
{
    public bool /*@b*/Done => true;
    public int /*@c*/Res() => 5;
    public void OnCompleted(Action a) => a();
}
class Thing { public Aw /*@a*/Wait() => new Aw(); }
class Aw2
{
    public bool /*@e*/IsCompleted => true;
    public int /*@f*/GetResult() => 6;
    public void /*@g*/Later(Action a) => a();
}
class Thing2 { public Aw2 /*@d*/GetAwaiter() => new Aw2(); }
class P
{
    static async Task<object> Run(dynamic d) { try { return await d; } catch (Exception e) { return e.GetType().Name; } }
    static void Main()
    {
        Console.WriteLine(Run(new Thing()).Result);
        Console.WriteLine(Run(new Thing2()).Result);
    }
}
