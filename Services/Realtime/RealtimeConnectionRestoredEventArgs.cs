using System;

namespace OccupancyMonitor.Services.Realtime
{
    public sealed class RealtimeConnectionRestoredEventArgs : EventArgs
    {
        public RealtimeConnectionRestoredEventArgs(bool isReconnection)
        {
            IsReconnection = isReconnection;
        }

        public bool IsReconnection { get; private set; }
    }
}
