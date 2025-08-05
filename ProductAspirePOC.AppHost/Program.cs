// Creates a new Aspire distributed application builder
var builder = DistributedApplication.CreateBuilder(args);

// Registers the backend API service project (`ApiService`) with the Aspire app host.
var apiService = builder.AddProject<Projects.ProductAspirePOC_ApiService>("apiservice");

// Add after registering apiService
var workerService = builder.AddProject<Projects.ProductAspirePOC_Worker>("workerservice")
    .WithReference(apiService);

var redis = builder.AddRedis("cache");
  apiService.WithReference(redis);
  workerService.WithReference(redis);

// Registers the frontend web project (`Web`) with the Aspire app host.
builder.AddProject<Projects.ProductAspirePOC_Web>("webfrontend")
    .WithExternalHttpEndpoints() // Makes the app accessible externally (useful for testing)
    .WithReference(apiService) // Ensures API service is started before the web app
    .WaitFor(apiService); // Frontend waits until backend is ready

builder.AddProject<Projects.ProductAspirePOC_Worker>("productaspirepoc-worker");

builder.Build().Run();
