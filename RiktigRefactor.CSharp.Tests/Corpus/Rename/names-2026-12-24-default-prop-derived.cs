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
[DefaultProperty(nameof(Total))] class O { public int /*@a*/Total { get; set; } } class D : O { public string Sum { get; set; } = ""; }
static class Program { static void Main() { Console.WriteLine(TypeDescriptor.GetDefaultProperty(typeof(D))!.PropertyType); } }
