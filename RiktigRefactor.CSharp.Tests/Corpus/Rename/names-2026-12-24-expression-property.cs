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
class O { public string /*@a*/Total { get; set; } = "O"; public string Sum2 = ""; }
static class Program { static void Main() { Console.WriteLine(System.Linq.Expressions.Expression.Property(System.Linq.Expressions.Expression.New(typeof(O)), nameof(O.Total)).Type); } }
