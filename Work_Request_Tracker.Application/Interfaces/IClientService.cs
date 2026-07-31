using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.Client;

namespace Work_Request_Tracker.Application.Interfaces
{
    public interface IClientService
    {
        Task<IEnumerable<ClientResponseDto>> GetAllAsync();
        Task<ClientResponseDto> CreateAsync(ClientRequestDto request);

    }
}
