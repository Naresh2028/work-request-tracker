using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.WorkRequest;
using Work_Request_Tracker.Domain.Entities;

namespace Work_Request_Tracker.Application.Interfaces
{
    public interface IWorkRequestRepository
    {
        Task<PagedResponseDto<WorkRequest>> GetAllAsync(WorkRequestQueryDto query);
        Task<WorkRequest?> GetByIdAsync(int id);
        Task CreateAsync(WorkRequest request);
        Task UpdateAsync(WorkRequest request);
        Task UpdateStatusAsync(WorkRequest request);
        Task AddNoteAsync(Note request);
    }
}
