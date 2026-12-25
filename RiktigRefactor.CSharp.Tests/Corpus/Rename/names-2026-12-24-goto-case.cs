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
class O { public int /*@a*/Total = 1; public string S(string k) { switch (k) { case "x": goto case nameof(Total); case nameof(Total): return "hit"; default: return "miss"; } } }
static class Program { static void Main() { Console.WriteLine(new O().S("Total")); } }
