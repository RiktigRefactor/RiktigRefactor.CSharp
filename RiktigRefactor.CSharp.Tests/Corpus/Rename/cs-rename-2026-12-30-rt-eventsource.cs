// ATTACK a Go2
using System;
using System.Diagnostics.Tracing;
class S : EventSource { [Event(1)] public void /*@a*/Go() => WriteEvent(1); } class L : EventListener { protected override void OnEventSourceCreated(EventSource s) { if (s is S) EnableEvents(s, EventLevel.LogAlways); } protected override void OnEventWritten(EventWrittenEventArgs e) => Console.WriteLine(e.EventName); }
class P { static void Main() { using var s = new S(); using var l = new L(); s.Go(); } }
