using System;

namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
class InterceptsLocationAttribute(int version, string data) : Attribute
{
    public int Version => version;

    public string Data => data;
}
