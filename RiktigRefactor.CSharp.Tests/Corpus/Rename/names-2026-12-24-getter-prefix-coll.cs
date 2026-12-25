// ATTACK a get_Sum
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
class B { public int Sum { get; set; } } class O : B { public int /*@a*/get_Total() => 1; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethod(nameof(O.get_Total)) is not null); } }
