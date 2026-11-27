using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;

namespace MyWebAPI.Tests.Integration;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private MongoDbRunner? _runner;

    public IMongoDatabase? TestDatabase { get; private set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            _runner = MongoDbRunner.Start();

            var clientDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(IMongoClient));
            if (clientDescriptor != null)
                services.Remove(clientDescriptor);

            var mongoClient = new MongoClient(_runner.ConnectionString);
            services.AddSingleton<IMongoClient>(mongoClient);

            var dbDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(IMongoDatabase));
            if (dbDescriptor != null)
                services.Remove(dbDescriptor);

            var testDb = mongoClient.GetDatabase("CrowdfundingTestDb");
            services.AddScoped<IMongoDatabase>(_ => testDb);

            TestDatabase = testDb;
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _runner?.Dispose();
    }
}
