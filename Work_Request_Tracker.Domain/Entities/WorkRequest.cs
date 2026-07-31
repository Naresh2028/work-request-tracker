using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Work_Request_Tracker.Domain.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Work_Request_Tracker.Domain.Entities
{
    public class WorkRequest
    {
        public int WorkRequestId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public Priorities Priority { get; set; }
        public Status Status { get; set; }
        public required DateTime DueDate { get; set; }
        public required DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate  { get; set; }

        public List<Note> Notes { get; set; } = new List<Note>();

        public Client Client { get; set; } = null;
        public int ClientId { get; set; }

    }
}
