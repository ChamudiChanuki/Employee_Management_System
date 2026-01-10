using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Domain.Entities;
using EmployeeManagement.Infrastructure.Cosmos;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagement.Infrastructure.Repositories
{
    public class CosmosEmployeeRepository : IEmployeeRepository
    {
        private readonly Container _container;

        public CosmosEmployeeRepository(CosmosClient client, IOptions<CosmosOptions> options)
        {
            var opt = options.Value;
            _container = client.GetContainer(opt.DatabaseName, opt.ContainerName);
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            var response = await _container.CreateItemAsync(
                item: employee,
                partitionKey: new PartitionKey(employee.Department)
            );

            return response.Resource;
        }

        public async Task<IReadOnlyList<Employee>> GetAllAsync()
        {
            var query = _container.GetItemQueryIterator<Employee>(
                new QueryDefinition("SELECT * FROM c ORDER BY c.createdAtUtc DESC")
            );

            var results = new List<Employee>();
            while (query.HasMoreResults)
            {
                var page = await query.ReadNextAsync();
                results.AddRange(page);
            }

            return results;
        }
    }
}
