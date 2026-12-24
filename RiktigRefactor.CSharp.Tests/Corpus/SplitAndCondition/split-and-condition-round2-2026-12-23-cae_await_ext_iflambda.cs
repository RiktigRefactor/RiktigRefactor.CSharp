// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class S { public S(Action a) { a(); } }
static class L { public static TaskAwaiter GetAwaiter(this S s) { Console.WriteLine("called"); return Task.CompletedTask.GetAwaiter(); } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        M().Wait();
    }
    static async Task M()
    {
        await new S(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
}
