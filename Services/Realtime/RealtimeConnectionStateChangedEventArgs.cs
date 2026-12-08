using System;

namespace OccupancyMonitor.Services.Realtime
{
    public sealed class RealtimeConnectionStateChangedEventArgs : EventArgs
    {
        public RealtimeConnectionStateChangedEventArgs(RealtimeConnectionState state, string message)
        {
            State = state;
            Message = message;
        }

        public RealtimeConnectionState State { get; private set; }
        public string Message { get; private set; }
    }
}
