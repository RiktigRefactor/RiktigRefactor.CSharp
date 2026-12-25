// ATTACK a Sum
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
class C { public string S; public C([CallerMemberName] string e = "") { S = e; } }
class O { public C /*@a*/Total = new(); }
static class Program { static void Main() { Console.WriteLine(new O().Total.S); } }
