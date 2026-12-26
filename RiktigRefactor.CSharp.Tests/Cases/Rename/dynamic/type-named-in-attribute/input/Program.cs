using System;
using System.ComponentModel;

namespace Shop
{
    [TypeConverter("Shop.PriceConverter")]
    class Price
    {
    }

    class /*|*/PriceConverter : TypeConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) => destinationType == typeof(int);
    }

    class Program
    {
        static void Main()
        {
            if (!TypeDescriptor.GetConverter(typeof(Price)).CanConvertTo(typeof(int)))
            {
                throw new Exception("The converter is found by its name.");
            }
        }
    }
}
