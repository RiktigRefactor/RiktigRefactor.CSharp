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
class O { public void M(object? /*@a*/total) { try { ArgumentNullException.ThrowIfNull(total); } catch (ArgumentNullException) { Console.WriteLine("null"); } } }
static class Program { static void Main() { new O().M(null); } }
