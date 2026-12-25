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
class O { public string M(int /*@a*/total, bool b) { try { throw new ArgumentException("m", b ? nameof(total) : nameof(b)); } catch (ArgumentException e) { return e.ParamName!; } } }
static class Program { static void Main() { Console.WriteLine(new O().M(1, true)); } }
