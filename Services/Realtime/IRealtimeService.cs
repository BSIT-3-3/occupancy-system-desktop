using System;
using System.Threading.Tasks;
using OccupancyMonitor.Models.Realtime;

namespace OccupancyMonitor.Services.Realtime
{
    public interface IRealtimeService : IDisposable
    {
        RealtimeConnectionState State { get; }
        bool IsConnected { get; }

        event EventHandler<RealtimeConnectionStateChangedEventArgs> StateChanged;
        event EventHandler<RealtimeConnectionRestoredEventArgs> ConnectionRestored;
        event EventHandler<RealtimeEventReceivedEventArgs<OccupancyChangedData>> OccupancyChanged;
        event EventHandler<RealtimeEventReceivedEventArgs<AssistanceEventData>> AssistanceCreated;
        event EventHandler<RealtimeEventReceivedEventArgs<AssistanceEventData>> AssistanceUpdated;

        Task ConnectAsync(string accessToken);
        Task DisconnectAsync();
    }
}
