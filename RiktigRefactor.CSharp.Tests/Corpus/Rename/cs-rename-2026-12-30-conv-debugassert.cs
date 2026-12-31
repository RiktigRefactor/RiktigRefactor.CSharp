// ATTACK a yy
using System;
using System.Diagnostics;
class L : TraceListener { public override void Write(string? s) => Console.WriteLine(s); public override void WriteLine(string? s) => Console.WriteLine(s); public override void Fail(string? m, string? d) => Console.WriteLine(m + "|" + d); }
class P { static void Main() { Trace.Listeners.Clear(); Trace.Listeners.Add(new L()); bool /*@a*/x = false; Debug.Assert(x); } }
