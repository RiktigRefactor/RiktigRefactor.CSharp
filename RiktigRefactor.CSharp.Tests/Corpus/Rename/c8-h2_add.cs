// ATTACK a Put
// ATTACK b Add
using System.Collections;
class C : IEnumerable { public string L = ""; public void /*@a*/Add(int x) { L += "i"; } public void Add(long x) { L += "l"; } public void /*@b*/Push(string s) { L += "s"; } public void Add(object o) { L += "o"; } public IEnumerator GetEnumerator() { yield break; } }
class P { static void Main() { var c = new C { 1, "x" }; C d = [1, "y"]; c.Push("z"); System.Console.WriteLine(c.L + d.L); } }
