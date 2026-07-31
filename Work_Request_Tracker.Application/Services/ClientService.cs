using System;
using System.Collections.Generic;
using System.Text;
using Work_Request_Tracker.Application.Dtos.Client;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Domain.Entities;

namespace Work_Request_Tracker.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _repo;
        public ClientService(IClientRepository repo)
        {
            _repo = repo;
        }
        public async Task<ClientResponseDto> CreateAsync(ClientRequestDto request)
        {
            var entity = new Client
            {
                ClientName = request.ClientName,
            };

            await _repo.CreateAsync(entity);

            return ToResponseDto(entity);
        }

        public async Task<IEnumerable<ClientResponseDto>> GetAllAsync()
        {
            var clients = await _repo.GetAllAsync();

            return clients.Select(ToResponseDto);
        }

        private ClientResponseDto ToResponseDto(Client client)
        {
            return new ClientResponseDto(
                client.ClientId,
                client.ClientName
            );
        }
    }
}
