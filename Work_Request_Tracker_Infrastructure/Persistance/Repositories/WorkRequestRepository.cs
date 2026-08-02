using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.WorkRequest;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Domain.Entities;
using Work_Request_Tracker.Infrastructure.Persistance.Data;

namespace Work_Request_Tracker.Infrastructure.Persistance.Repositories
{
    public class WorkRequestRepository : IWorkRequestRepository
    {
        private readonly AppDbContext _dbContext;
        public WorkRequestRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task CreateAsync(WorkRequest request)
        {
            _dbContext.WorkRequests.Add(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<PagedResponseDto<WorkRequest>> GetAllAsync(WorkRequestQueryDto query)
        {
            var workRequests = _dbContext.WorkRequests
                                    .Include(w => w.Client)
                                    .Include(w => w.Notes)
                                    .AsQueryable();

            //Search Filter
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                workRequests = workRequests.Where(w =>
                        w.Title.Contains(query.Search));
            }

            //Status Filter
            if (query.Status.HasValue)
            {
                workRequests = workRequests.Where(w =>
                         w.Status == query.Status.Value);
            }

            //Total Count
            int count = await workRequests.CountAsync();

            // Pagination Filter
            var items = workRequests
                        .Skip((query.PageNumber - 1) * query.PageSize)
                        .Take(query.PageSize);

            return new PagedResponseDto<WorkRequest>(items, count);

        }

        public async Task<WorkRequest?> GetByIdAsync(int id)
        {
            return await _dbContext.WorkRequests
                                    .Include(w => w.Client)
                                    .Include(w => w.Notes)
                                    .FirstOrDefaultAsync(w => w.WorkRequestId == id);
        }

        public async Task UpdateAsync(WorkRequest request)
        {
            _dbContext.WorkRequests.Update(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateStatusAsync(WorkRequest request)
        {
            _dbContext.WorkRequests.Update(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddNoteAsync(Note request)
        {
            _dbContext.Notes.Add(request);
            await _dbContext.SaveChangesAsync();
        }
    }
}
