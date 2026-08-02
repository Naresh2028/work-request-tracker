using System;
using System.Collections.Generic;
using System.Text;

namespace Work_Request_Tracker.Application.Dtos.WorkRequest
{
    public record PagedResponseDto<T>(IEnumerable<T> Items, int TotalItems);
    
}
