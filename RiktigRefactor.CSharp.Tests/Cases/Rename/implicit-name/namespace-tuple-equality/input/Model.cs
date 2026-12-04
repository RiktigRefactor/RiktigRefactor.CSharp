using System;
using System.Collections.Generic;

namespace Model
{
    public struct Bag
    {
    }
}

namespace First
{
    public static class FirstExtensions
    {
        extension(Model.Bag)
        {
            public static bool operator ==(Model.Bag left, Model.Bag right) => 1 == 1;

            public static bool operator !=(Model.Bag left, Model.Bag right) => 1 != 1;
        }
    }
}

namespace /*|*/Second
{
    public static class SecondExtensions
    {
        extension(Model.Bag)
        {
            public static bool operator ==(Model.Bag left, Model.Bag right) => 2 == 1;

            public static bool operator !=(Model.Bag left, Model.Bag right) => 2 != 1;
        }
    }
}
