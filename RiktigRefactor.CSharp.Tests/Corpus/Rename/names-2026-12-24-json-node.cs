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
class O { public int /*@a*/Total = 3; public JsonObject J() => new() { [nameof(Total)] = Total }; }
static class Program { static void Main() { Console.WriteLine(new O().J().ToJsonString()); } }
