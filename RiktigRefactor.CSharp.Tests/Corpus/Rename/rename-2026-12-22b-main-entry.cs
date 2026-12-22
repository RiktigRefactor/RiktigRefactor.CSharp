// ATTACK a Main
// ATTACK b Main
// ATTACK c Start
using System;
using System.Threading.Tasks;
class P
{
    static async Task /*@c*/Main() { await Task.Yield(); Console.WriteLine("async main"); }
    static void /*@a*/Run() { Console.WriteLine("sync run"); }
}
class Q
{
    static void /*@b*/Go(string[] args) { Console.WriteLine("q go"); }
}
