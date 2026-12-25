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
static class A2 { public static void Equal(object a, object b, [CallerArgumentExpression(nameof(a))] string e = "") { if (!Equals(a, b)) Console.WriteLine(e); } }
static class Program { static void Main() { var /*@a*/total = 1; A2.Equal(total, 2); } }
