using System;
using OccupancyMonitor.Models.Realtime;

namespace OccupancyMonitor.Services.Realtime
{
    public sealed class RealtimeEventReceivedEventArgs<TData> : EventArgs
    {
        public RealtimeEventReceivedEventArgs(RealtimeEventEnvelope<TData> envelope)
        {
            Envelope = envelope;
        }

        public RealtimeEventEnvelope<TData> Envelope { get; private set; }
    }
}
