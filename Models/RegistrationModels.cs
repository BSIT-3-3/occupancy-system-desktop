namespace OccupancyMonitor.Models
{
    public sealed class RegistrationRequest
    {
        public string username { get; set; }
        public string password { get; set; }
        public string confirm_password { get; set; }
        public string first_name { get; set; }
        public string middle_name { get; set; }
        public string last_name { get; set; }
        public string contact_number { get; set; }
    }

    public sealed class RegistrationResponse
    {
        public string message { get; set; }
    }
}
