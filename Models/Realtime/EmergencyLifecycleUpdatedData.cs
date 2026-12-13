using System.Collections.Generic;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class EmergencyLifecycleUpdatedData
    {
        public int broadcast_id { get; set; }
        public string change { get; set; }
        public List<int> target_ids { get; set; }
    }
}
