using Clients.Application.Queries;
using Clients.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Application.Handlers
{
    public class GetAllClientsHandler : IRequestHandler<GetAllClientsQuery, List<Client>>
    {
        private readonly IClientRepository _repository;

        public GetAllClientsHandler(IClientRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Client>> Handle(GetAllClientsQuery request, CancellationToken cancellationToken)
        {
            return await _repository.GetAllClients();
        }
    }
}
