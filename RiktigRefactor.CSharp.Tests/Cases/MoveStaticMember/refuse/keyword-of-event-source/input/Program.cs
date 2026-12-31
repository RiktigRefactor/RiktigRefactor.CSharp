using System;
using System.Diagnostics.Tracing;

class RequestEvents : EventSource
{
    public class Keywords
    {
        public const EventKeywords /*|*/Slow = (EventKeywords)1;
    }

    [Event(1, Keywords = Keywords.Slow)]
    public void Request() => WriteEvent(1);
}

class Target
{
}

class Program
{
    static void Main()
    {
        if (EventSource.GenerateManifest(typeof(RequestEvents), "x", EventManifestOptions.None)?.Contains("name=\"Slow\"", StringComparison.Ordinal) != true)
        {
            throw new Exception("The manifest names the keyword after the constant in `Keywords`.");
        }
    }
}
