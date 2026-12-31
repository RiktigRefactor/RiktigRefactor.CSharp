// ATTACK a await
// ATTACK b async
// ATTACK c yield
using System;
class P { static int /*@a*/F(int i) => i; static void Main() { Console.WriteLine(F(-1)); G().Wait(); async b = new async(); Console.WriteLine(b.V); } static async System.Threading.Tasks.Task G() { Console.WriteLine(P.F(3)); await System.Threading.Tasks.Task.CompletedTask; } }
class /*@b*/async { public int V; } class /*@c*/Y { }
