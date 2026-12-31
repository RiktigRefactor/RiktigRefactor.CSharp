// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization;
class M { static void Main() { try { new DataContractSerializer(typeof(P<int>)).WriteObject(new MemoryStream(), new P<int> { V = new X() }); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
[DataContract, KnownType(methodName: "Kts")] record P<T> { [DataMember] public object? V { get; set; } static IEnumerable<Type> Kts() => R.Kts(); }
class R { public static IEnumerable<Type> /*@a*/Kts() => new[] { typeof(X) }; }
[DataContract] class X { }
class Q { }
