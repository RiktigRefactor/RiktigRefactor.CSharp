// ATTACK a Dispose
// ATTACK b Dispose
using System;
class B : IDisposable { void IDisposable.Dispose() => Console.WriteLine("B.Dispose"); }
class D : B, IDisposable { public void /*@a*/Close() => Console.WriteLine("D.Close"); }
class M : System.IO.MemoryStream, IDisposable { public void /*@b*/Shut() => Console.WriteLine("M.Shut"); }
class P { static void Main() { using (new D()) { } using (new M()) { } new D().Close(); new M().Shut(); } }
