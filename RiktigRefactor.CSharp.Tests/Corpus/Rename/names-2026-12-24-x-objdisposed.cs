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
class O { public int Q = 1; public static string F(int /*@a*/total) { return new ObjectDisposedException(nameof(total)).ObjectName.Length > 0 ? "y" : "n"; } }
static class Program { static void Main() { Console.WriteLine(O.F(1)); } }
