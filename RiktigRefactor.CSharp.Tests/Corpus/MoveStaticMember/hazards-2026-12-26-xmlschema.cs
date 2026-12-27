// ATTACK a T
using System;
[System.Xml.Serialization.XmlSchemaProvider("Sch")] public class Xs : System.Xml.Serialization.IXmlSerializable { public static System.Xml.XmlQualifiedName /*@a*/Sch(System.Xml.Schema.XmlSchemaSet s) => new("q", "urn:n"); public System.Xml.Schema.XmlSchema GetSchema() => null; public void ReadXml(System.Xml.XmlReader r) { } public void WriteXml(System.Xml.XmlWriter w) { w.WriteString("v"); } }
public class T { }
public class P { public static void Main() { try { var sw = new System.IO.StringWriter(); new System.Xml.Serialization.XmlSerializer(typeof(Xs)).Serialize(sw, new Xs()); Console.WriteLine(sw.ToString().Contains("urn:n")); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
