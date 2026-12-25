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
class O { const string N = nameof(Total); public int /*@a*/Total => 4; public static object? F() => typeof(O).GetProperty(N)!.GetValue(new O()); }
static class Program { static void Main() { Console.WriteLine(O.F()); } }
