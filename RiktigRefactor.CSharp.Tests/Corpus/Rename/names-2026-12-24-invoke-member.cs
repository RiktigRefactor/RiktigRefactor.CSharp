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
class O { public string /*@a*/Total() => "O"; }
static class Program { static void Main() { Console.WriteLine(typeof(O).InvokeMember(nameof(O.Total), BindingFlags.InvokeMethod | BindingFlags.Public | BindingFlags.Instance, null, new O(), null)); } }
