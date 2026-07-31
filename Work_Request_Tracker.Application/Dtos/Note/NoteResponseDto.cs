using System;
using System.Collections.Generic;
using System.Text;

namespace Work_Request_Tracker.Application.Dtos.Note
{
    public record NoteResponseDto(int NoteId, string? Description, int WorkRequestId);
}
