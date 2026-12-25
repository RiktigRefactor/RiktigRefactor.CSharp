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
class O<T> { public string /*@a*/Total() => typeof(T).Name; }
static class Program { static void Main() { Console.WriteLine(typeof(O<int>).GetMethod(nameof(O<int>.Total))!.Invoke(new O<int>(), null)); } }
