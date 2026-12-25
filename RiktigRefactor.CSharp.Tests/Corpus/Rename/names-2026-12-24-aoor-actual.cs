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
class O { public string M(int /*@a*/total) { var e = new ArgumentOutOfRangeException("p", nameof(total), "m"); return (string)e.ActualValue!; } }
static class Program { static void Main() { Console.WriteLine(new O().M(1)); } }
