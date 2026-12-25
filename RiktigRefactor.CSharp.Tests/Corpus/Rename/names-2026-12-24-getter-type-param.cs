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
class O { public string /*@a*/Total => "O"; } class R { public string Total => "R"; }
static class G { public static object? F<T>(T t) => typeof(T).GetProperty(nameof(O.Total))?.GetValue(t); }
static class Program { static void Main() { Console.WriteLine(G.F(new R()) ?? "none"); } }
