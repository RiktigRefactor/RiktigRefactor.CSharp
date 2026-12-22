// ATTACK sel Foo
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static Task<int> awaitFoo(int x) { return Task.FromResult(-1); } static async Task<int> M(int x) { var r = await/*[sel*/(Task.FromResult(x + 1))/*]sel*/; return r; } static void Main() { Console.WriteLine(M(1).Result); } }
