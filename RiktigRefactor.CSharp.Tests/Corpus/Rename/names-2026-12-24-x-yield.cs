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
class O { public int Q = 1; public static string F(int /*@a*/total) { static IEnumerable<string> Y(int a) { yield return nameof(a); } return string.Join("", Y(1)) + nameof(total); } }
static class Program { static void Main() { Console.WriteLine(O.F(1)); } }
