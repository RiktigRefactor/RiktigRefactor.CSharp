// ATTACK a Fetch
// ATTACK b Done
// ATTACK c Result
// ATTACK d GetAwaiter
using System; using System.Threading.Tasks; using System.Runtime.CompilerServices;
class Aw : INotifyCompletion { public bool /*@b*/IsCompleted => true; public int /*@c*/GetResult() => 7; public void OnCompleted(Action a) => a(); }
class Able { public Aw /*@a*/GetAwaiter() => new Aw(); }
class Able2 { public Aw /*@d*/Obtain() => new Aw(); }
class P { static async Task Main() { dynamic d = new Able(); Console.WriteLine(await d); dynamic e = new Able2(); try { Console.WriteLine(await e); } catch (Exception x) { Console.WriteLine(x.GetType().Name); } Console.WriteLine(new Able2().Obtain().GetResult()); } }
