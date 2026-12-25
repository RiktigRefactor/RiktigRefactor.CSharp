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
static class G { public static void N(object? o, [CallerArgumentExpression(nameof(o))] string? n = null) { try { ArgumentNullException.ThrowIfNull(o, n); } catch (ArgumentNullException e) { Console.WriteLine(e.ParamName); } } }
class O { public void M(object? /*@a*/total) => G.N(total); }
static class Program { static void Main() { new O().M(null); } }
