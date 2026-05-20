using mini_api.Data.Entities;
using mini_api.Services;
using System.Runtime.CompilerServices;

namespace mini_api.Endpoints
{
    public static class CustomerEndpoints
    {

        public static void MapCustomerEndpoints(WebApplication app)
        {

            app.MapPost("/customers", async (Customer customer, CosmosDbService cosmosDb) =>
            {
                var createdCustomer = await cosmosDb.AddCustomerAsync(customer);
                return Results.Created($"/customers/{createdCustomer.Id}", createdCustomer);
            });


            app.MapGet("/customers", async (CosmosDbService cosmosDb) =>
            {
                var customers = await cosmosDb.GetAllCustomersAsync();
                return Results.Ok(customers);
            });

            app.MapGet("/customers/{id}", async (string id, CosmosDbService cosmosDb) =>
            {
                var customer = await cosmosDb.GetCustomerByIsAsync(id);

                return customer is null 
                    ? Results.NotFound()
                    : Results.Ok(customer);
            });

            app.MapPut("/customers/{id}", async (string id, Customer customer, CosmosDbService cosmoDb) =>
            {
                customer.Id = id;

                var updatedCustomer = await cosmoDb.UpdateCustomerAsync(customer);

                return Results.Ok(updatedCustomer);

            });

            app.MapDelete("/customers/{id}", async (string id, CosmosDbService cosmoDb) =>
            {
                await cosmoDb.DeleteCustomerAsync(id);
                return Results.NoContent();
            });

            app.MapGet("/customers/search/{searchTerm}", async (
                string searchTerm,
                CosmosDbService cosmosDb) =>
            {
                return Results.Ok(await cosmosDb.SearchCustomersAsync(searchTerm));
            });




        }
    }
}
