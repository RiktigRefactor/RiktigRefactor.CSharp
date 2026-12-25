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
[assembly: AssemblyMetadata("k", nameof(O.Total))]
class O { public int /*@a*/Total; }
static class Program { static void Main() { Console.WriteLine(typeof(O).Assembly.GetCustomAttribute<AssemblyMetadataAttribute>()!.Value); } }
