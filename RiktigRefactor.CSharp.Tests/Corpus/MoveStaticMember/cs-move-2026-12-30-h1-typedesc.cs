// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations; using System.Xml; using System.Xml.Schema; using System.Xml.Serialization; using System.Reflection;
class P { public static int /*@a*/F() => 1; }
class M { static void Main() { try { Console.WriteLine(System.ComponentModel.TypeDescriptor.GetReflectionType(typeof(P)).GetMethod("F") == null); } catch (Exception e) { Console.WriteLine((e.InnerException ?? e).GetType()); } } }
class Q { }
