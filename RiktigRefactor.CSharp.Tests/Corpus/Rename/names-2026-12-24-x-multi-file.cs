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
class O { public int /*@a*/Total; }
static class Program { static void Main() { Console.WriteLine(K.V); } }
//// FILE K.cs
static class K { public const string V = nameof(O.Total); }
