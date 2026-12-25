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
class O { [Obsolete("Use " + nameof(Total))] public int Old; public int /*@a*/Total; }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetFields()[0].GetCustomAttribute<ObsoleteAttribute>()!.Message); } }
