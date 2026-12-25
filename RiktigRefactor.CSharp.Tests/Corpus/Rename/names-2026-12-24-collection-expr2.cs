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
class O { public int /*@a*/Total; public static List<string> F() => [nameof(Total), "x"]; }
static class Program { static void Main() { Console.WriteLine(string.Join("+", O.F())); } }
