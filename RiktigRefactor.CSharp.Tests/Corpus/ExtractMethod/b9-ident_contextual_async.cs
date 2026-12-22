// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P { static async Task Main() { int var = 2; int dynamic = 3; int field = 4; int value = 5; int nameof = 8; int scoped = 10; int extension = 1; int args = 1; int global = 3; int partial = 4; int unmanaged = 5; int notnull = 7; int with = 8; int when = 9; int on = 1; int init = 2; int allows = 5; int and = 1; int or = 2; int not = 3;
   var b = /*[sel*/var + dynamic + field + value + nameof + scoped + extension + args + global + partial + unmanaged + notnull + with + when + on + init + allows + and + or + not/*]sel*/; await Task.Yield(); Console.WriteLine(b); } }
