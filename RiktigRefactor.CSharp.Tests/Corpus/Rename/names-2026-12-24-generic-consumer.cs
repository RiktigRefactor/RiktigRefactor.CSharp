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
class Box<T> { public List<T> L = new(); public Box<T> Add(T t) { L.Add(t); return this; } }
class O { public int /*@a*/Total = 1; }
static class Program { static void Main() { Console.WriteLine(new Box<string>().Add(nameof(O.Total)).L[0]); } }
