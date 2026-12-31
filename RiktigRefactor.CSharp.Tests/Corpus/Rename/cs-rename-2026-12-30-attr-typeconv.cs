// ATTACK a CC
using System;
using System.Reflection;
[System.ComponentModel.TypeConverter("Conv")] class P { static void Main() { Console.WriteLine(System.ComponentModel.TypeDescriptor.GetConverter(typeof(P)) is Conv); } }
class /*@a*/Conv : System.ComponentModel.TypeConverter { }
