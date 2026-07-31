using System;
using System.Collections.Generic;
using System.Text;

namespace Work_Request_Tracker.Domain.Entities
{
    public class Client
    {
        public int ClientId { get; set; }
        public required string ClientName { get; set; }
        public ICollection<WorkRequest> WorkRequests { get; set; } = new List<WorkRequest>();
    }
}
