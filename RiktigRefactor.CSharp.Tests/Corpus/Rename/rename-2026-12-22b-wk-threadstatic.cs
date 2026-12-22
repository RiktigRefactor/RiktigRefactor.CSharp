// ATTACK a Marker
// ATTACK b ThreadStaticAttribute
// ATTACK c Sys2
using System;
using System.Threading;
namespace System
{
    class /*@a*/ThreadStaticAttribute : Attribute { }
}
namespace /*@c*/System
{
    class /*@b*/TSA : Attribute { }
}
class P
{
    [ThreadStatic] static int a = 0;
    [TSA] static int b = 0;
    static void Main()
    {
        a = 1; b = 1;
        var t = new Thread(() => { Console.WriteLine($"{a} {b}"); });
        t.Start(); t.Join();
    }
}
