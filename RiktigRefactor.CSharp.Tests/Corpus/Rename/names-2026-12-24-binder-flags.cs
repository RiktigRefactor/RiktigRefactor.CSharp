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
class O { public string /*@a*/Total(int x) => "O"; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetMethod(nameof(O.Total), BindingFlags.Public | BindingFlags.Instance, null, [typeof(int)], null)!.Invoke(new O(), [1])); } }
