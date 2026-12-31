// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization;
[DataContract] class B { public static IEnumerable<Type> /*@a*/Kts() => new[] { typeof(X) }; }
[DataContract, KnownType("Kts")] class P : B { [DataMember] public object? V; }
[DataContract] class X { }
class M { static void Main() { try { new DataContractSerializer(typeof(P)).WriteObject(new MemoryStream(), new P { V = new X() }); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
class Q { }
