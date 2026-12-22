// ATTACK sel Extracted
using System;
using System.Threading;
class P { volatile int flag; int count; long big;
  void M() { int local = 3; /*[sel*/Interlocked.Add(ref count, local); Volatile.Write(ref big, 9); flag = count; int snap = Interlocked.Exchange(ref local, 10);/*]sel*/ Console.WriteLine(flag + " " + count + " " + big + " " + snap + " " + local); }
  static void Main() { new P().M(); } }
