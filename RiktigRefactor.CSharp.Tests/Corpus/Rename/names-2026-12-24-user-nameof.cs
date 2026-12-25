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
class O { static string nameof(object o) => "own"; public string M() { int /*@a*/total = 1; return nameof(total); } }
static class Program { static void Main() { Console.WriteLine(new O().M()); } }
