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
class O { public int /*@a*/Total; public static bool F(string[] a) => a is [nameof(Total), ..]; }
static class Program { static void Main() { Console.WriteLine(O.F(["Total"])); } }
