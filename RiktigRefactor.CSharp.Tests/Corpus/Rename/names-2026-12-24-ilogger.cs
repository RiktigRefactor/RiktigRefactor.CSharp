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
interface ILogger { void Log(string m, params object?[] a); }
class L : ILogger { public void Log(string m, params object?[] a) => Console.WriteLine(m + string.Join(",", a)); }
class O { public int /*@a*/Total = 1; public void M(ILogger l) => l.Log("{Name}={Value}", nameof(Total), Total); }
static class Program { static void Main() { new O().M(new L()); } }
