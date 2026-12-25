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
class O { public int /*@a*/Total = 1; }
static class H { public static string T(object o, [CallerArgumentExpression(nameof(o))] string e = "") => e; }
static class Program { static void Main() { var o = new O(); Console.WriteLine(H.T(new { o.Total }) + new { o.Total }); } }
