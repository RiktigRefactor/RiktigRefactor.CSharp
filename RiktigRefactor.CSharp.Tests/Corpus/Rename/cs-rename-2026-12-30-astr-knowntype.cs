// ATTACK a Chk
using System;
using System.Reflection;
using System.Runtime.Serialization;
[KnownType("Types")] public class A { static Type[] /*@a*/Types() => new[] { typeof(B) }; } public class B : A { }
class P { static void Main() { var m = new System.IO.MemoryStream(); try { new DataContractSerializer(typeof(A)).WriteObject(m, new B()); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
