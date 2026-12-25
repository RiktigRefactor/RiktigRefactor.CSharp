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
class O { public event Action? /*@a*/Total; public void R() => Total?.Invoke(); }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetField(nameof(O.Total), BindingFlags.NonPublic | BindingFlags.Instance) is not null); } }
