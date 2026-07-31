using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Dtos.WorkRequest
{
    // Only Status Update
    public record UpdateStatusRequestDto(Status Status);
}
