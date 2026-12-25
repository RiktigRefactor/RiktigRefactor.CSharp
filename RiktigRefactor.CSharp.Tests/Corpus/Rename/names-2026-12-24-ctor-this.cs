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
class O { public string K; public O(int /*@a*/total) : this(nameof(total)) { } public O(string k) { K = k; } }
static class Program { static void Main() { Console.WriteLine(new O(1).K); } }
