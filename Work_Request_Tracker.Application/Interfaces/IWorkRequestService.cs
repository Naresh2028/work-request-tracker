using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.Note;
using Work_Request_Tracker.Application.Dtos.WorkRequest;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Interfaces
{
    public interface IWorkRequestService
    {
        Task<PagedResponseDto<WorkRequestResponseDto>> GetAllAsync(WorkRequestQueryDto query);
        Task<WorkRequestResponseDto?> GetByIdAsync(int id);
        Task<WorkRequestResponseDto> CreateAsync(WorkRequestRequestDto request);
        Task<bool> UpdateAsync(int workRequestId, WorkRequestRequestDto request);
        Task<bool> UpdateStatusAsync(int workRequestId, Status status);
        Task<bool> AddNoteAsync(int workRequestId, NoteRequestDto request);
    }
}
