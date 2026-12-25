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
class B { public string? C; public B HasColumnName(string n) { C = n; return this; } }
class O { public int /*@a*/Total { get; set; } }
static class Program { static void Main() { Console.WriteLine(new B().HasColumnName(nameof(O.Total)).C); } }
