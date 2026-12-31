// ATTACK a ReqBegin
// ATTACK b JobStart
// ATTACK c JobStop
using System;
using System.Diagnostics.Tracing;
class S : EventSource { [Event(1)] public void /*@a*/ReqStart() => WriteEvent(1); [Event(2)] public void ReqStop() => WriteEvent(2); [Event(3)] public void /*@b*/A() => WriteEvent(3); [Event(4)] public void /*@c*/B() => WriteEvent(4); } class L : EventListener { protected override void OnEventSourceCreated(EventSource s) { if (s is S) EnableEvents(s, EventLevel.LogAlways); if (s.Name == "System.Threading.Tasks.TplEventSource") EnableEvents(s, EventLevel.LogAlways, (EventKeywords)0x80); } protected override void OnEventWritten(EventWrittenEventArgs e) { if (e.EventSource is S) Console.WriteLine((int)e.Opcode + " " + (e.ActivityId != Guid.Empty)); } }
class P { static void Main() { using var l = new L(); using var s = new S(); s.ReqStart(); s.ReqStop(); s.A(); s.B(); } }
