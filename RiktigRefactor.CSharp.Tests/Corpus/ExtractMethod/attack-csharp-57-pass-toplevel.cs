// ATTACK a Extracted
// ATTACK b Extracted
using System;
using System.Threading.Tasks;
/*[a*/await Task.Yield();
Console.WriteLine("top");/*]a*/
var v = /*[b*/await Task.FromResult(3)/*]b*/;
Console.WriteLine(v);
