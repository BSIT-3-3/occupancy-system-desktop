namespace OccupancyMonitor.Services.Realtime
{
    public enum RealtimeConnectionState
    {
        Disconnected,
        Connecting,
        Connected,
        Reconnecting,
        AuthenticationRequired,
        Stopped,
        Faulted
    }
}
