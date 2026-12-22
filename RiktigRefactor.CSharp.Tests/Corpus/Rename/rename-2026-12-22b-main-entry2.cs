// ATTACK a Go
// ATTACK b Main
using System;
using System.Threading.Tasks;
class P
{
    static void /*@a*/Main() { Console.WriteLine("sync main"); }
}
class Q
{
    static async Task Main(string[] args) { await Task.Yield(); Console.WriteLine("q async"); }
}
class R<T>
{
    static void /*@b*/Start() { Console.WriteLine("generic"); }
}
