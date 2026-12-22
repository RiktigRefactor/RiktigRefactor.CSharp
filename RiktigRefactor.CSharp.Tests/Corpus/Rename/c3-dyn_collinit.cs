// ATTACK a Add
using System.Collections;
class C : IEnumerable { public string Log = ""; public void Add(object o) { Log += "obj;"; } public void /*@a*/Put(int i) { Log += "int;"; } public IEnumerator GetEnumerator() => throw null!; }
class P { static void Main() { dynamic d = 5; var c = new C { d }; c.Put(1); System.Console.WriteLine(c.Log); } }
