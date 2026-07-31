using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Dtos.WorkRequest
{
    public record WorkRequestQueryDto(int PageNumber = 1, int PageSize = 10, string Search = "", Status? Status = null);
}
