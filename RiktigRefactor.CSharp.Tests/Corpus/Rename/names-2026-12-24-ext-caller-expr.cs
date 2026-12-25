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
static class E { public static string Text(this object o, [CallerArgumentExpression(nameof(o))] string t = "") => t; }
static class Program { static void Main() { var /*@a*/total = 1; Console.WriteLine(total.Text()); } }
