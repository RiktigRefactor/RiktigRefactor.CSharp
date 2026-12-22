// ATTACK a Size
// ATTACK b Count
using System.Collections.Generic;
interface IHasLength { int /*@a*/Count => -1; }
interface IHasSize { int /*@b*/Size => -2; }
class L : List<int>, IHasLength, IHasSize { }
class P { static void Main() { var l = new L { 1, 2, 3 }; System.Console.WriteLine(((IHasLength)l).Count); System.Console.WriteLine(((IHasSize)l).Size); } }
