using Microsoft.Azure.Cosmos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace EmployeeManagement.Infrastructure.Cosmos
{
    public class CosmosDbInitializer
    {
        private readonly CosmosClient _client;
        private readonly CosmosOptions _opt;

        public CosmosDbInitializer(CosmosClient client, IOptions<CosmosOptions> options)
        {
            _client = client;
            _opt = options.Value;
        }

        public async Task InitializeAsync()
        {
            var db = await _client.CreateDatabaseIfNotExistsAsync(_opt.DatabaseName);

            await db.Database.CreateContainerIfNotExistsAsync(
                id: _opt.ContainerName,
                partitionKeyPath: "/department"
            );
        }
    }
}
