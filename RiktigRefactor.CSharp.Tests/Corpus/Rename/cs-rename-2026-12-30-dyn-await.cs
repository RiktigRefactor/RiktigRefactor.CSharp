// ATTACK a GetAwaiter
using System;
using System.Threading.Tasks;
class C { public System.Runtime.CompilerServices.TaskAwaiter<int> /*@a*/G() => Task.FromResult(1).GetAwaiter(); }
class P { static void Main() => M().GetAwaiter().GetResult(); static async Task M() { dynamic d = new C(); try { Console.WriteLine(await d); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
