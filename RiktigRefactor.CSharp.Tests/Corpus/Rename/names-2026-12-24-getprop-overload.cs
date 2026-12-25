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
class O { public string /*@a*/Total(int x) => "i"; public string Total(string x) => "s"; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethod(nameof(O.Total), new[] { typeof(string) })?.Invoke(new O(), new object[] { "" }) ?? "none"); } }
