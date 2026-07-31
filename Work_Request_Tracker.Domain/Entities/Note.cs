using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace Work_Request_Tracker.Domain.Entities
{
    public class Note
    {
        public int NoteId { get; set; }
        public string? Description { get; set; }

        public WorkRequest WorkRequest { get; set; }
        public int WorkRequestId { get; set; }
    }
}
