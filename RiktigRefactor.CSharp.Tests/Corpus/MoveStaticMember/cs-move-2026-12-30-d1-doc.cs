// ATTACK a Q
// ATTACK b Q
using System;
class P {
  /// <summary>x <see cref="Z"/> <see cref="F(int)"/></summary>
  /// <param name="i">i</param>
  public static int /*@a*/F(int i) => Z() + i;
  /// <inheritdoc cref="F"/>
  internal static int /*@b*/Z() => 1; static void Main() => Console.WriteLine(F(2)); }
/// <see cref="P.F(int)"/>
class Q { }
