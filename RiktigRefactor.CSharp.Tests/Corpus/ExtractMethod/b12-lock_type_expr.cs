// ATTACK sel Extracted
using System;
using System.Threading;
class P { static Lock Get(Lock l) => l; static void Main() { Lock l = new(); object o = l; lock (/*[sel*/Get(l)/*]sel*/) { Console.WriteLine(l.IsHeldByCurrentThread + " " + Monitor.IsEntered(o)); } } }
