using Microsoft.Azure.Cosmos;
using MvcCoreCosmosDb.Models;

namespace MvcCoreCosmosDb.Services
{
    public class ServiceCosmosDb
    {
        private CosmosClient cosmosClient;
        private Container containerCosmos;

        public ServiceCosmosDb(CosmosClient client,
            Container container)
        {
            this.containerCosmos = container;
            this.cosmosClient = client;
        }

        public async Task CreateDatabaseAsync()
        {
            await this.cosmosClient.CreateDatabaseIfNotExistsAsync
                ("vehiculoscosmos");
            ContainerProperties properties =
                new ContainerProperties("containercoches", "/id");
            await this.cosmosClient.GetDatabase("vehiculoscosmos")
                .CreateContainerIfNotExistsAsync(properties);
        }

        public async Task CreateCocheAsync(Coche car)
        {
            await this.containerCosmos
                .CreateItemAsync<Coche>
                (car, new PartitionKey(car.Id));

        }

        public async Task<List<Coche>> GetCochesAsync()
        {
            var query =
                this.containerCosmos.GetItemQueryIterator<Coche>();
            List<Coche> coches = new List<Coche>();
            while(query.HasMoreResults)
            {
                var results = await query.ReadNextAsync();
                coches.AddRange(results);
            }
            return coches;
        }

        public async Task<Coche> FindCocheAsync(string id)
        {
            ItemResponse<Coche> response = 
                await this.containerCosmos.ReadItemAsync<Coche>
                (id.ToString(), new PartitionKey(id));
            return response.Resource;
        }

        public async Task DeleteCocheAsync(string id)
        {
            await this.containerCosmos
                .DeleteItemAsync<Coche>
                (id.ToString(), new PartitionKey(id));
        }

        public async Task UpdateCocheAsync(Coche car)
        {
            await this.containerCosmos.
                UpsertItemAsync<Coche>
                (car, new PartitionKey(car.Id));
        }
        public async Task<List<Coche>>
            GetCochesMarcaAsync(string marca)
        {
            string sql = "SELECT * FROM c WHERE "
                + "c.Marca = '" + marca + "'";
            QueryDefinition definition = new QueryDefinition(sql);
            var query =
                this.containerCosmos.GetItemQueryIterator<Coche>(definition);
            List<Coche> coches = new List<Coche>();
            while (query.HasMoreResults)
            {
                var results = await query.ReadNextAsync();
                coches.AddRange(results);
            }
            return coches;
        }
    }
}
