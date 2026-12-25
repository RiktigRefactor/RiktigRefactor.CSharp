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
class S { public string T = ""; public S A(object o, [CallerArgumentExpression(nameof(o))] string e = "") { T += e; return this; } }
static class Program { static void Main() { var /*@a*/total = 1; Console.WriteLine(new S().A(total).A(2).A(total + 1).T); } }
