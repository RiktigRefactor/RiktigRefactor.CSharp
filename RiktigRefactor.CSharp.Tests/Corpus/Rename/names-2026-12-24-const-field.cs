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
class O { public const string Key = nameof(Total); public int /*@a*/Total = 1; }
static class Program { static void Main() { Console.WriteLine(O.Key); } }
