// ATTACK a -
// ATTACK b -
static class E {
    extension(ref int i) { public int this[int k] { get => i += k; set => i = value; } }
}
class P { static void Main() { int i = 1; var r = /*[a*/i[5]/*]a*/; Console.WriteLine(i); /*[b*/i[0] = 9;/*]b*/ Console.WriteLine(i); } }
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;
