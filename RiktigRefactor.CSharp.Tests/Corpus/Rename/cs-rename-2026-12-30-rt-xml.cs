// ATTACK a ShouldSerializeB
// ATTACK b ASpecified
using System;
public class D { public int A { get; set; } = 1; public int B { get; set; } = 2; public bool /*@a*/F() => false; [System.Xml.Serialization.XmlIgnore] public bool /*@b*/G { get; set; } }
class P { static void Main() { var w = new System.IO.StringWriter(); new System.Xml.Serialization.XmlSerializer(typeof(D)).Serialize(w, new D()); Console.WriteLine(w.ToString().Length); } }
