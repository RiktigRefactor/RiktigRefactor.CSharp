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
class C : System.Collections.IEnumerable { public string S = ""; public void Add(int x, [CallerArgumentExpression(nameof(x))] string e = "") => S += e; public System.Collections.IEnumerator GetEnumerator() => throw new Exception(); }
static class Program { static void Main() { int /*@a*/total = 1; Console.WriteLine(new C { total, 2 }.S); } }
