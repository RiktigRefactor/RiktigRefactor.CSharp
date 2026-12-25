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
class O { public virtual string /*@a*/Total => "O"; public object? G() => GetType().GetProperty(nameof(Total))!.DeclaringType; } class D : O { public string Sum => "d"; }
static class Program { static void Main() { Console.WriteLine(new D().G()); } }
