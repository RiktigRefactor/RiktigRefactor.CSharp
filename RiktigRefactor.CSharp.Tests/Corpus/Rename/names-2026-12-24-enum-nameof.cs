// ATTACK a Rouge
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
enum C { /*@a*/Red, Blue = 2 }
static class Program { static void Main() { Console.WriteLine((int)Enum.Parse<C>(nameof(C.Red)) + "|" + nameof(C.Blue)[0] + (int)C.Red); } }
