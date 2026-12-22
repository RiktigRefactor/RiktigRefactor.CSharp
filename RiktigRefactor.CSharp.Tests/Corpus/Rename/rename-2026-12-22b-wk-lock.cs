// ATTACK a Lok
// ATTACK b Lock
// ATTACK c Enter
// ATTACK d Scope2
// ATTACK e Dispose2
using System;
namespace System.Threading
{
    class /*@a*/Lock
    {
        public Scope /*@c*/EnterScope() { Console.WriteLine("enter scope"); return new Scope(); }
        public ref struct /*@d*/Scope { public void /*@e*/Dispose() { Console.WriteLine("exit scope"); } }
    }
    class /*@b*/Lck
    {
        public Scope EnterScope() { Console.WriteLine("enter scope 2"); return new Scope(); }
        public ref struct Scope { public void Dispose() { Console.WriteLine("exit scope 2"); } }
    }
}
class P
{
    static void Main()
    {
        var l = new System.Threading.Lock();
        lock (l) { Console.WriteLine("in"); }
        var l2 = new System.Threading.Lck();
        lock (l2) { Console.WriteLine("in2"); }
    }
}
