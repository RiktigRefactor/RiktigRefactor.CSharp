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
class Z { public int /*@a*/Total { get; set; } }
[DefaultProperty(nameof(Z.Total))] class O { public int Total { get; set; } }
static class Program { static void Main() { Console.WriteLine(TypeDescriptor.GetDefaultProperty(typeof(O)) is not null); } }
