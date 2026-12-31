// ATTACK a Q
using System; using System.IO; using System.Collections.Generic; using System.Runtime.Serialization; using System.ComponentModel.DataAnnotations; using System.Xml; using System.Xml.Schema; using System.Xml.Serialization; using System.Reflection;
[XmlSchemaProvider(nameof(P.Sch))] public class P : IXmlSerializable { public static XmlQualifiedName /*@a*/Sch(XmlSchemaSet s) { Console.WriteLine("sch"); return new("int", "http://www.w3.org/2001/XMLSchema"); } public XmlSchema? GetSchema() => null; public void ReadXml(XmlReader r) { } public void WriteXml(XmlWriter w) { } }
class M { static void Main() { try { var w = new StringWriter(); new XmlSerializer(typeof(P)).Serialize(w, new P()); Console.WriteLine(w.ToString().Length); } catch (Exception e) { Console.WriteLine((e.InnerException ?? e).GetType()); } } }
class Q { }
