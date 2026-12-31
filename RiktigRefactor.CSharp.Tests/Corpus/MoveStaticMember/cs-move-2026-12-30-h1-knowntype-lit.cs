// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations; using System.Xml; using System.Xml.Schema; using System.Xml.Serialization; using System.Reflection;
[DataContract, KnownType("Kts")] class P { [DataMember] public object? V; public static IEnumerable<Type> /*@a*/Kts() => new[] { typeof(X) }; } [DataContract] class X { }
class M { static void Main() { try { new DataContractSerializer(typeof(P)).WriteObject(new MemoryStream(), new P { V = new X() }); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine((e.InnerException ?? e).GetType()); } } }
class Q { }
