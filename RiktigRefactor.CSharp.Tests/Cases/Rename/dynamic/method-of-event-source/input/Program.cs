using System;
using System.Diagnostics.Tracing;

class RequestEvents : EventSource
{
    [Event(1)]
    public void /*|*/RequestStart() => WriteEvent(1);

    [Event(2)]
    public void RequestStop() => WriteEvent(2);
}

class Listener : EventListener
{
    public string? First;

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source is RequestEvents)
        {
            EnableEvents(source, EventLevel.LogAlways);
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs written) => First ??= written.EventName + " " + written.Opcode;
}

class Program
{
    static void Main()
    {
        using var listener = new Listener();
        using var events = new RequestEvents();
        events.RequestStart();
        if (listener.First != "RequestStart Start")
        {
            throw new Exception("The event has the name of the method, and starts an activity: " + listener.First);
        }
    }
}
