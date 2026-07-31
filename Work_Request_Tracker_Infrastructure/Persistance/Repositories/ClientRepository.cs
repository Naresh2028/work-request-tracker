using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Domain.Entities;
using Work_Request_Tracker.Infrastructure.Persistance.Data;

namespace Work_Request_Tracker.Infrastructure.Persistance.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly AppDbContext _dbContext;

        public ClientRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task CreateAsync(Client client)
        {
            _dbContext.Clients.Add(client);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Client>> GetAllAsync()
        {
            return await _dbContext.Clients
                .OrderBy(c => c.ClientName)
                .ToListAsync();
        }
    }
}
