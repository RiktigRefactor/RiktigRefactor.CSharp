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
class S { public static string A(object value, [CallerArgumentExpression("value")] string /*@a*/text = "") => text; }
static class Program { static void Main() { Console.WriteLine(S.A(1 + 2)); } }
