using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Dtos.WorkRequest
{
    //Create/Update
    public record WorkRequestRequestDto(
                        string Title,
                        string Description,
                        Priorities Priority,
                        Status Status,
                        DateTime DueDate,
                        int ClientId
        );

}
