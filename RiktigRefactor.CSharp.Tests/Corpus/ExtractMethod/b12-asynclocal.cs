// ATTACK sel Extracted
using System;
using System.Threading;
using System.Threading.Tasks;
class P { static AsyncLocal<int> al = new(); static async Task M() { await Task.Yield(); /*[sel*/al.Value = 5; int v = al.Value;/*]sel*/ Console.WriteLine(v + " " + al.Value); await Task.Yield(); Console.WriteLine(al.Value); }
  static void Main() { al.Value = 1; M().Wait(); Console.WriteLine(al.Value); } }
