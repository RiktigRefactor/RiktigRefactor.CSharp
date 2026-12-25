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
class E([CallerMemberName] string field = "") : Exception("bad") { public string Field => field; }
class O { public void /*@a*/Total() { try { throw new E(); } catch (E e) { Console.WriteLine(e.Field); } } }
static class Program { static void Main() { new O().Total(); } }
