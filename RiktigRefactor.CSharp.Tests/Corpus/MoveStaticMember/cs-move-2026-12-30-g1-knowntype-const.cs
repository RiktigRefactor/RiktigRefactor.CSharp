// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization;
class Nm { public const string N = "K" + "ts"; public const string N2 = nameof(P.Kts); }
[DataContract, KnownType(Nm.N2)] class P { [DataMember] public object? V; public static IEnumerable<Type> /*@a*/Kts() => new[] { typeof(X) }; }
[DataContract] class X { }
class M { static void Main() { try { new DataContractSerializer(typeof(P)).WriteObject(new MemoryStream(), new P { V = new X() }); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
class Q { }
