// ATTACK a Sum
// ATTACK b Changed
// ATTACK c Conv
// ATTACK d Schema
// ATTACK e Prov
// ATTACK f Item3
using System; using System.ComponentModel; using System.Linq; using System.Reflection;
namespace App {
[DefaultProperty("Total")] [DefaultEvent("Moved")] [TypeConverter("App.Cv")] [TypeDescriptionProvider("App.Tp")] class X { public int /*@a*/Total { get; set; } = 1; public event EventHandler /*@b*/Moved; }
class /*@c*/Cv : TypeConverter { public override bool CanConvertTo(ITypeDescriptorContext c, Type t) => t == typeof(int); }
class /*@e*/Tp : TypeDescriptionProvider { public Tp() : base(TypeDescriptor.GetProvider(typeof(object))) { } }
[System.Xml.Serialization.XmlSchemaProvider("Sch")] public class Xs : System.Xml.Serialization.IXmlSerializable { public static System.Xml.XmlQualifiedName /*@d*/Sch(System.Xml.Schema.XmlSchemaSet s) => new("q", "urn:n"); public System.Xml.Schema.XmlSchema GetSchema() => null; public void ReadXml(System.Xml.XmlReader r) { } public void WriteXml(System.Xml.XmlWriter w) { w.WriteString("v"); } }
[DefaultMember("Dm")] class Df { public int /*@f*/Dm => 6; }
class P { static void Main() { Console.WriteLine(TypeDescriptor.GetDefaultProperty(typeof(X))?.PropertyType); Console.WriteLine(TypeDescriptor.GetDefaultEvent(typeof(X))?.EventType); Console.WriteLine(TypeDescriptor.GetConverter(typeof(X)).CanConvertTo(typeof(int)));
 try { var sw = new System.IO.StringWriter(); new System.Xml.Serialization.XmlSerializer(typeof(Xs)).Serialize(sw, new Xs()); Console.WriteLine(sw.ToString().Contains("urn:n")); } catch (Exception e) { Console.WriteLine(e.GetType()); }
 Console.WriteLine(typeof(Df).GetDefaultMembers().Length); } } }
