using Clients.Application;
using Clients.Domain;
using System.Collections.Concurrent;
using System.ComponentModel;

namespace Clients.Infrastructure
{
    public class ClientRepository : IClientRepository
    {
        private readonly ConcurrentDictionary<string, Client> _clients;

        public ClientRepository()
        {
            _clients = new ConcurrentDictionary<string, Client>();
            SeedMockData();
        }

        private void SeedMockData()
        {
            var mockClients = new List<Client>
            {
                new Client { Id = "1", Name = "John Doe", Age = 30, Gender = "Male", Email = "john.doe@email.com", Contact = "123-456-7890" },
                new Client { Id = "2", Name = "Jane Smith", Age = 25, Gender = "Female", Email = "jane.smith@email.com", Contact = "098-765-4321" },
                new Client { Id = "3", Name = "Bob Johnson", Age = 35, Gender = "Male", Email = "bob.johnson@email.com", Contact = "555-123-4567" }
            };

            foreach (var client in mockClients)
            {
                _clients.TryAdd(client.Id, client);
            }
        }

        // Implement GetAllClients
        public async Task<List<Client>> GetAllClients()
        {
            await Task.Delay(50); // Simulate async operation
            return _clients.Values.ToList();
        }

        // Implement GetClientById
        public async Task<Client> GetClientById(string id)
        {
            await Task.Delay(50); // Simulate async operation
            _clients.TryGetValue(id, out var client);
            return client;
        }

        // Implement AddClient
        public async Task AddClient(Client client)
        {
            await Task.Delay(50); // Simulate async operation
            if (_clients.TryAdd(client.Id, client))
            {
                Console.WriteLine($"Successfully added client ID: {client.Id}");
            }
            else
            {
                Console.WriteLine($"Client with ID {client.Id} already exists");
            }
        }

        // Implement UpdateClient
        public async Task UpdateClient(Client client)
        {
            await Task.Delay(50); // Simulate async operation
            _clients.AddOrUpdate(client.Id, client, (key, oldValue) => client);
        }

        // Implement DeleteClient
        public async Task DeleteClient(string id)
        {
            await Task.Delay(50); // Simulate async operation
            if (_clients.TryRemove(id, out var removedClient))
            {
                Console.WriteLine($"Successfully deleted client ID: {id}");
            }
            else
            {
                Console.WriteLine($"Client with ID {id} not found");
            }
        }
    }
}
