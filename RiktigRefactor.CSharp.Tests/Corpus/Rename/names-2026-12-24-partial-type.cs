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
partial class O { public int /*@a*/Total { get; set; } }
partial class O { public string K => nameof(Total); }
static class Program { static void Main() { Console.WriteLine(new O().K); } }
