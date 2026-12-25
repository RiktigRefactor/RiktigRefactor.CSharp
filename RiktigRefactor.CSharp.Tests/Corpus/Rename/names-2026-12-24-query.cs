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
static class Q { public static string Select<T>(this T[] a, Func<T, int> f, [CallerArgumentExpression(nameof(f))] string e = "") => e; }
static class Program { static void Main() { var a = new[] { 1 }; Console.WriteLine(from /*@a*/total in a select total + 1); } }
