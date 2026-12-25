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
class DP { public string N = ""; public static DP Register(string n, Type t, Type o) => new() { N = n }; }
class O { public static readonly DP TotalProperty = DP.Register(nameof(Total), typeof(int), typeof(O)); public int /*@a*/Total { get; set; } }
static class Program { static void Main() { Console.WriteLine(O.TotalProperty.N); } }
