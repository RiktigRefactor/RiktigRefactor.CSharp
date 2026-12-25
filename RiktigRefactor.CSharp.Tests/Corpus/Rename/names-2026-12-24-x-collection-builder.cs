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
[CollectionBuilder(typeof(Bd), nameof(Bd.Make))] class Cc : List<int> { }
static class Bd { public static Cc /*@a*/Make(ReadOnlySpan<int> s) { var c = new Cc(); foreach (var x in s) c.Add(x * 2); return c; } }
static class Program { static void Main() { Cc c = [1, 2]; Console.WriteLine(c[1]); } }
