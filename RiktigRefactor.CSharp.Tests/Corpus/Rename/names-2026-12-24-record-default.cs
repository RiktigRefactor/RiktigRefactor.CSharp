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
record O(int /*@a*/Total, string K = "x") { public static string S = nameof(Total); }
static class Program { static void Main() { Console.WriteLine(O.S); } }
