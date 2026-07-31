using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.Note;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Dtos.WorkRequest
{
    // List / Detail
    public record WorkRequestResponseDto(
                          int WorkRequestId,
                          string Title,
                          string Description,
                          Priorities Priority,
                          Status Status,
                          DateTime DueDate,
                          DateTime? UpdateDate,
                          string ClientName,
                          IEnumerable<NoteResponseDto> Notes
        );
}
