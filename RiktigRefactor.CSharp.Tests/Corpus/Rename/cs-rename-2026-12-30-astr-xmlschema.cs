// ATTACK a Chk
using System;
using System.Reflection;
using System.Xml.Serialization;
[XmlSchemaProvider("Sch")] public class A : IXmlSerializable { public static System.Xml.XmlQualifiedName /*@a*/Sch(System.Xml.Schema.XmlSchemaSet s) => new("n", "u"); public System.Xml.Schema.XmlSchema? GetSchema() => null; public void ReadXml(System.Xml.XmlReader r) { } public void WriteXml(System.Xml.XmlWriter w) { } }
class P { static void Main() { try { new XmlSerializer(typeof(A)); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
