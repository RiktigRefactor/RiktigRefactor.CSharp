// ATTACK b Spot
using System;
class P { static void Main() { D d = () => { }; Console.WriteLine(d); } }
delegate void /*@b*/D();
