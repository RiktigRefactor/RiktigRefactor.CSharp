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
interface B { int /*@a*/Total { get; } } interface I : B { }
static class Program { static void Main() { Console.WriteLine(typeof(I).GetProperty(nameof(I.Total)) is null); } }
