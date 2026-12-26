// ATTACK a -
// ATTACK c -
// ATTACK d -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
var fs = new List<Func<int>>();
for (int i = 0; i < 2; i++)
{
    /*@a*/if (true) { int c = i; fs.Add(() => c); }
}
/*@b*/if (false) { await Task.Yield(); }
/*@c*/if (false) { return; }
/*@d*/if (true)
{
    Console.WriteLine(Local());
}
Console.WriteLine(fs[0]() + fs[1]());
Console.WriteLine(typeof(Program).GetMethod("<Main>$", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.ReturnType.Name);
int Local() => 5;
