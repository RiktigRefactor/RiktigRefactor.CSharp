// ATTACK a CC
// ATTACK b Mm
using System;
using System.Reflection;
[System.ComponentModel.TypeConverter("N.Conv, Program, Version=1.0.0.0")] class P { static void Main() { Console.WriteLine(((System.ComponentModel.TypeConverterAttribute)Attribute.GetCustomAttribute(typeof(P), typeof(System.ComponentModel.TypeConverterAttribute))!).ConverterTypeName.Length + new N.Conv().V); } }
namespace /*@b*/N { class /*@a*/Conv : System.ComponentModel.TypeConverter { public int V; } }
