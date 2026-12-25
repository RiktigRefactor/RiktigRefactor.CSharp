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
class C { public string S; public C(int x, [CallerArgumentExpression(nameof(x))] string e = "") { S = e; } }
class D : C { public D(int /*@a*/total) : base(total + 1) { } }
static class Program { static void Main() { Console.WriteLine(new D(1).S); } }
