// ATTACK a GetEnumerator
using System;
using System.Collections.Generic;
class C { public IEnumerator<int> /*@a*/G() { yield return 1; } }
class P { static void Main() { dynamic d = new C(); try { foreach (var x in d) Console.WriteLine(x); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
