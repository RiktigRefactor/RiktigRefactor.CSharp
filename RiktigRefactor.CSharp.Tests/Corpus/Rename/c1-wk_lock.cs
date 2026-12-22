// ATTACK a Lock2
// ATTACK b Enter
// ATTACK c Threading2
namespace System./*@c*/Threading { class /*@a*/Lock { public Scope /*@b*/EnterScope() { System.Console.WriteLine("EnterScope"); return default; } public ref struct Scope { public void Dispose() { System.Console.WriteLine("ExitScope"); } } } }
class P { static void Main() { var l = new System.Threading.Lock(); lock (l) { System.Console.WriteLine("in"); } } }
