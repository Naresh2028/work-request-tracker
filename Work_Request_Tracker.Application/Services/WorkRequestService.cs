using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.Note;
using Work_Request_Tracker.Application.Dtos.WorkRequest;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Domain.Entities;
using Work_Request_Tracker.Domain.Enums;

namespace Work_Request_Tracker.Application.Services
{
    public class WorkRequestService : IWorkRequestService
    {
        private readonly IWorkRequestRepository _repo;
        public WorkRequestService(IWorkRequestRepository repo)
        {
            _repo = repo;
        }
        public async Task<WorkRequestResponseDto> CreateAsync(WorkRequestRequestDto request)
        {
            var entity = ToEntity(request);

            await _repo.CreateAsync(entity);

            var created = await _repo.GetByIdAsync(entity.WorkRequestId);

            return ToResponseDto(created!);
        }

        public async Task<PagedResponseDto<WorkRequestResponseDto>> GetAllAsync(WorkRequestQueryDto query)
        {
            var requests = await _repo.GetAllAsync(query);
            return new PagedResponseDto<WorkRequestResponseDto>(requests.Items.Select(ToResponseDto), requests.TotalItems);
        }

        public async Task<WorkRequestResponseDto?> GetByIdAsync(int id)
        {
            var request = await _repo.GetByIdAsync(id);

            if (request != null)
            {
                return ToResponseDto(request);
            }

            return null;
        }

        public async Task<bool> UpdateAsync(int workRequestId, WorkRequestRequestDto request)
        {
            var updateRequest = await _repo.GetByIdAsync(workRequestId);

            if (updateRequest == null)
            {
                return false;
            }

            updateRequest.Title = request.Title;
            updateRequest.Description = request.Description;
            updateRequest.Priority = request.Priority;
            updateRequest.Status = request.Status;
            updateRequest.DueDate = request.DueDate;
            updateRequest.ClientId = request.ClientId;
            updateRequest.UpdatedDate = DateTime.UtcNow;

            await _repo.UpdateAsync(updateRequest);

            return true;
        }

        public async Task<bool> UpdateStatusAsync(int workRequestId, Status status)
        {
            var updateRequest = await _repo.GetByIdAsync(workRequestId);

            if (updateRequest == null)
            {
                return false;
            }

            updateRequest.UpdatedDate = DateTime.UtcNow;
            updateRequest.Status = status;

            await _repo.UpdateStatusAsync(updateRequest);

            return true;
        }

        public async Task<bool> AddNoteAsync(int workRequestId, NoteRequestDto request)
        {
            var workRequest = await _repo.GetByIdAsync(workRequestId);

            if (workRequest == null)
            {
                return false;
            }

            var notes = new Note
            {
                Description = request.Description,
                WorkRequestId = workRequestId,
            };


            await _repo.AddNoteAsync(notes);

            return true;
        }

        private WorkRequestResponseDto ToResponseDto(WorkRequest workRequest)
        {
            return new WorkRequestResponseDto(
                workRequest.WorkRequestId,
                workRequest.Title,
                workRequest.Description,
                workRequest.Priority,
                workRequest.Status,
                workRequest.DueDate,
                workRequest.UpdatedDate,
                workRequest.Client?.ClientName ?? string.Empty,
                workRequest.Notes.Select(ToNoteResponseDto) ?? Enumerable.Empty<NoteResponseDto>()
            );
        }
        private NoteResponseDto ToNoteResponseDto(Note note)
        {
            return new NoteResponseDto(
                note.NoteId,
                note.Description,
                note.WorkRequestId
            );
        }
        private WorkRequest ToEntity(WorkRequestRequestDto request)
        {
            return new WorkRequest
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                Status = request.Status,
                DueDate = request.DueDate,
                ClientId = request.ClientId,
                CreatedDate = DateTime.UtcNow
            };
        }
    }
}
