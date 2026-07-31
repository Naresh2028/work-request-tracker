using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Domain.Entities;

namespace Work_Request_Tracker.Application.Interfaces
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllAsync();
        Task CreateAsync(Client client);
    }
}
