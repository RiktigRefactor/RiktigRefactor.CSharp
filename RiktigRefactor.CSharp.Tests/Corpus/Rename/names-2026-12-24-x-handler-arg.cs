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
[InterpolatedStringHandler] ref struct Hh { public string S; public Hh(int l, int c, int p) { S = "" + p; } public void AppendLiteral(string x) { S += x; } }
class O { public static string F(int /*@a*/pre, [InterpolatedStringHandlerArgument(nameof(pre))] Hh h) => h.S; }
static class Program { static void Main() { Console.WriteLine(O.F(4, $"z")); } }
