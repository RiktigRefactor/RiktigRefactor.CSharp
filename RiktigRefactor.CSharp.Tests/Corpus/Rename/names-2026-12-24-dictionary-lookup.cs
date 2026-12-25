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
class O { public int /*@a*/Total = 3; }
static class Program { static void Main() { var d = new Dictionary<string, int> { ["Total"] = 5 }; Console.WriteLine(d.TryGetValue(nameof(O.Total), out var v) ? v : -1); } }
