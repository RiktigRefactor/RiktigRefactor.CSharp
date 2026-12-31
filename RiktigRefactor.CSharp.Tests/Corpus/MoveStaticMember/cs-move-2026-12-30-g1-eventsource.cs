// ATTACK a Q
using System; using System.Diagnostics.Tracing;
class ES : EventSource { public class Keywords { public const EventKeywords /*@a*/Abc = (EventKeywords)1; } [Event(1, Keywords = Keywords.Abc)] public void E() => WriteEvent(1); }
class M { static void Main() { Console.WriteLine(EventSource.GenerateManifest(typeof(ES), "x", EventManifestOptions.None)?.Contains("Abc", StringComparison.Ordinal)); } }
class Q { }
