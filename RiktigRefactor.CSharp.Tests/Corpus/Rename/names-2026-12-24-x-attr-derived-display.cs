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
[DebuggerDisplay("{x}", Name = nameof(Total), Type = nameof(Total))] class O { int x = 1; public int /*@a*/Total => x; }
static class Program { static void Main() { Console.WriteLine(new O().Total); } }
