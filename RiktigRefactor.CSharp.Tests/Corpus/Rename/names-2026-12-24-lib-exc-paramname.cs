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
class O { public static string M(int /*@a*/total) => new ArgumentException("m", nameof(total)).ParamName!; }
static class Program { static void Main() { Console.WriteLine(O.M(1).Length > 0); } }
