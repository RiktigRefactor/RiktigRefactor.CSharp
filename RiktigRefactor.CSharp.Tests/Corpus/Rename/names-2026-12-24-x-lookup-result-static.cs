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
class B { public static int /*@a*/Total => 1; } class O : B { }
static class Program { static void Main() { Console.WriteLine(typeof(O).GetProperty(nameof(O.Total), BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy) is not null); } }
