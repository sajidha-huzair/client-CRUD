using Clients.Domain;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Application.Queries
{
    public record GetAllClientsQuery() : IRequest<List<Client>>;
}
