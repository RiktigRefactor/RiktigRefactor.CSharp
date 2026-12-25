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
class S { public static string A(object o, [CallerArgumentExpression(nameof(o))] string e = "") => e; public static int /*@a*/Total(int x) => x; }
static class Program { static void Main() { Console.WriteLine(S.A(S.Total(3))); } }
