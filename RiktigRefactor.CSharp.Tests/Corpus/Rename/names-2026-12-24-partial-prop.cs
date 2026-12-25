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
partial class O { public partial string /*@a*/Total { get; } }
partial class O { public partial string Total => H.N(); }
static class H { public static string N([CallerMemberName] string n = "") => n; }
static class Program { static void Main() { Console.WriteLine(new O().Total); } }
