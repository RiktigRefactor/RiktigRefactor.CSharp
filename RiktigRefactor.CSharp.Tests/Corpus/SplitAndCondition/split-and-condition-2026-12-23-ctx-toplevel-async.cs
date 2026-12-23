// ATTACK a -
// ATTACK b -
using System;
using System.Threading.Tasks;
bool p = Environment.ProcessorCount > 0;
/*@a*/if (await Task.FromResult(p) && await Task.FromResult(!p) == false)
{
    await Task.Yield();
    Console.WriteLine("s");
}
Check(p);
void Check(bool q) { /*@b*/if (q && p) Console.WriteLine("t"); }
