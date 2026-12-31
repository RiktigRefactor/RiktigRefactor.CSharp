// ATTACK a Chk
using System;
using System.Reflection;
using System.Xml.Serialization;
public class A { [XmlIgnore] public K /*@a*/Kind; [XmlChoiceIdentifier("Kind")] [XmlElement("X", typeof(int)), XmlElement("Y", typeof(string))] public object? V; } public enum K { X, Y }
class P { static void Main() { try { new XmlSerializer(typeof(A)); Console.WriteLine("ok"); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }
