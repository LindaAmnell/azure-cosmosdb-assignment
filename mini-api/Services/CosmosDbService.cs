using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Serialization.HybridRow;
using mini_api.Data.Entities;
using Container = Microsoft.Azure.Cosmos.Container;

namespace mini_api.Services
{
    public class CosmosDbService
    {

        private readonly Container _container;
        

        public CosmosDbService(IConfiguration configuration)
        {

            var connectionString = configuration["CosmosDb:ConnectionString"];
            var databaseName = configuration["CosmosDb:DatabaseName"];
            var containerName = configuration["CosmosDb:ContainerName"];

            var client = new CosmosClient(connectionString);
            _container = client.GetContainer(databaseName, containerName);

        }


        public async Task<Customer> AddCustomerAsync(Customer customer )
        {
            var response = await _container.CreateItemAsync(
                customer,
                new PartitionKey(customer.Id)
                );

            return response.Resource;
        }


        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            var query = _container.GetItemQueryIterator<Customer>("SELECT * FROM c");
            var results = new List<Customer>();

            while (query.HasMoreResults)
            {
                results.AddRange(await query.ReadNextAsync());
            }

            return results;
        }


        public async Task<Customer?> GetCustomerByIsAsync(string id)
        {
            try
            {
                var response = await _container.ReadItemAsync<Customer>(
                    id,
                    new PartitionKey(id)
                    );

                return response.Resource;
            }
            catch
            {
                return null;
            }
        }

        public async Task<Customer> UpdateCustomerAsync(Customer customer)
        {
            var response = await _container.UpsertItemAsync(customer,
                new PartitionKey(customer.Id));

            return response.Resource;

        }

        public async Task DeleteCustomerAsync (string id)
        {
            await _container.DeleteItemAsync<Customer>(
                id,
                new PartitionKey(id));
        }

        public async Task<List<Customer>> SearchCustomersAsync(string searchTerm)
        {
            var query = _container.GetItemQueryIterator<Customer>(
                $"SELECT * FROM c " +
                $"WHERE CONTAINS(LOWER(c.Name), LOWER('{searchTerm}')) " +
                $"OR CONTAINS(LOWER(c.SalesPerson.Name), LOWER('{searchTerm}'))"
            );

            var results = new List<Customer>();

            while (query.HasMoreResults)
                results.AddRange(await query.ReadNextAsync());

            return results;
        }


    }
}
