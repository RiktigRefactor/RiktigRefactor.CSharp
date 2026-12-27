// ATTACK a Total2
// ATTACK b Conv
// ATTACK c Prox
using System; using System.ComponentModel; using System.Diagnostics;
[DebuggerDisplay("{Total}")] [TypeConverter("Cv")] class X { public int /*@a*/Total = 1; }
class /*@b*/Cv : TypeConverter { public override bool CanConvertTo(ITypeDescriptorContext c, Type t) => t == typeof(int); }
[TypeDescriptionProvider(typeof(int))] class /*@c*/Pr { }
class P { static void Main() { Console.WriteLine(TypeDescriptor.GetConverter(typeof(X)).CanConvertTo(typeof(int))); Console.WriteLine(new X().Total); } }
