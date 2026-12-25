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
static class G { public static void N(object? o, string n) { if (o is null) Console.WriteLine(n); } }
class O { public void M(object? /*@a*/total) => G.N(total, nameof(total)); }
static class Program { static void Main() { new O().M(null); } }
