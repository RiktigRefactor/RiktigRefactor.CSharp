// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations; using System.Xml; using System.Xml.Schema; using System.Xml.Serialization; using System.Reflection;
public class P { public static string /*@a*/Msg => "bad"; } class X { [Display(Name = nameof(P.Msg), ResourceType = typeof(P))] public int A { get; set; } }
class M { static void Main() { try { Console.WriteLine(typeof(X).GetProperty("A")!.GetCustomAttribute<DisplayAttribute>()!.GetName()); } catch (Exception e) { Console.WriteLine((e.InnerException ?? e).GetType()); } } }
class Q { }
