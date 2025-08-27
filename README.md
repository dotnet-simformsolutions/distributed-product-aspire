# ProductAspirePOC

## 📌 Prerequisites

Before implementing this PoC, ensure you have the following tools and configurations:

- **.NET SDK**: Version 8.0 or later.
- **Visual Studio**: Version 2022 or later with ASP.NET and web development workloads installed.
- **SQL Server**: For database operations.
- **Redis**: For caching (optional, will be started automatically via Aspire). 
- **Postman**: For API testing (optional).
- **Swagger**: Integrated for API documentation. <br><br>

## ℹ️ About the PoC

This Proof of Concept (PoC) demonstrates the capabilities of the .NET Aspire framework in building distributed applications. It includes features like service discovery, resilience, health checks, distributed caching, and OpenTelemetry for monitoring and diagnostics. <br><br>

## ❓ What is .NET Aspire?

.NET Aspire is a cloud-ready stack for building observable, production-ready, distributed applications. If you're new to .NET Aspire, here's what you need to know:

- **Orchestration**: Aspire provides a developer-friendly way to run and connect multiple projects/services
- **Service Discovery**: Services can find and communicate with each other without hardcoded URLs
- **Configuration Management**: Centralised configuration for your distributed system
- **Telemetry & Observability**: Built-in monitoring, logging, and tracing capabilities
- **Dashboard**: A visual interface to monitor your application health, resources, and telemetry

**Aspire Dashboard Preview** 
– The following previews(from the Media/ folder) illustrate how the Aspire dashboard helps monitor metrics, resources, and distributed traces.

| Visual | Description |
|--------|-------------|
| ![Metrics](Media/Metrics.gif) | The Aspire dashboard shows real-time metrics for your services |
| ![Resources](Media/Resources.gif) | View and manage all resources in your distributed application |
| ![Trace Details](Media/Trace_details.gif) | Detailed distributed tracing of requests across services | 


## 🚀 Why Use .NET Aspire

.NET Aspire is ideal for:

- Building scalable and resilient distributed systems.
- Simplifying service discovery and health monitoring.
- Integrating OpenTelemetry for observability.
- Accelerating development with pre-configured service defaults. <br><br>

## 📂 Solution Structure

- **ProductAspirePOC.ApiService**: ASP.NET Core Web API for product and weather data, with Redis caching and SQL Server persistence.
- **ProductAspirePOC.Web**: Blazor Server web frontend for product management and weather display.
- **ProductAspirePOC.Worker**: Background worker for product cleanup and scheduled tasks.
- **ProductAspirePOC.Shared**: Shared models and DTOs.
- **ProductAspirePOC.ServiceDefaults**: Shared configuration for health checks, telemetry, and service discovery.
- **ProductAspirePOC.AppHost**: Aspire orchestrator for local development and service wiring. <br><br>

## ⚙️ Implementation Steps

1. **Clone the Repository**:
   ```bash
   git clone <repository-url>
   ```

2. **Set Up the Database**:
   - Update the connection string in `appsettings.json` under the [`ProductAspirePOC.ApiService`](ProductAspirePOC.ApiService/appsettings.json) and [`ProductAspirePOC.Worker`](ProductAspirePOC.Worker/appsettings.json) projects.
   - Run migrations to set up the database schema:
     ```bash
     dotnet ef database update --project ProductAspirePOC.ApiService
     ```
     
3. **Configure Redis**:
   - Ensure Redis is running on `localhost:6379` or update the connection string in [`ProductAspirePOC.ApiService/Program.cs`](ProductAspirePOC.ApiService/Program.cs).

4. **Build the Solution**:
   Open the solution in Visual Studio and build it to restore dependencies and compile the projects.

5. **Run the Application**:
   - Start the ProductAspirePOC.AppHost project to initialise the distributed application.
    - Access the API via Swagger at `https://localhost:<Port>/swagger`.
    - Access the web frontend at `https://localhost:<Port>`.
    - The Aspire dashboard will open automatically in your browser, where you can monitor all services.

6. **Test the Application**:
   - Use Postman or Swagger to test the API endpoints.
   - Verify the web frontend by running the ProductAspirePOC.Web project. <br><br>

  
## 🛠️ How .NET Aspire Works

When you run the application:

- The AppHost project starts first and orchestrates all other services
- It launches Redis container for caching
- It starts the ApiService and connects it to Redis
- It starts the Worker service that performs background operations
- It starts the Web frontend and connects it to the API service
- The Aspire Dashboard launches to give you visibility into all components <br><br>

## ⚡ Configuration Details

- **Database**: Update the DefaultConnection string in `appsettings.json`.
- **Redis**: Default connection is `localhost:6379`. Update if needed.
- **Swagger**: Enabled in development mode for API testing.
- **OpenTelemetry**: Configure exporters in `appsettings.json` for telemetry data. <br><br>

## ✨ Features

- **Product Management**: CRUD operations for products via API and Blazor UI.
- **Background Cleanup**: [`ProductAspirePOC.Worker`](ProductAspirePOC.Worker/Worker.cs) removes products not updated in 30 days.
- **Redis Caching**: Product details are cached for faster retrieval.
- **OpenTelemetry**: Distributed tracing and metrics via Aspire defaults.
- **Service Discovery**: HTTP clients use Aspire's service discovery for resilient communication. <br><br>

## 📌 Use Cases

- **E-commerce Platform**: Demonstrates product management and weather forecasting APIs.
- **Microservices Architecture**: Showcases integration between backend API and frontend web applications.
- **Monitoring and Diagnostics**: Uses OpenTelemetry for tracing and metrics. <br><br>

## 🐞 Troubleshooting

- **Database Connection Issues**:
  - Ensure SQL Server is running and the connection string is correct.
  - Check firewall settings if accessing a remote database.

- **Redis Issues**:
  - Ensure Redis is running on `localhost:6379` or update the connection string in your configuration.
  - If using Windows containers, you may need a specific Redis configuration for Windows container compatibility.

- **Swagger Not Loading**:
  - Verify the application is running in development mode.
  - Check the `launchSettings.json` file for the correct environment configuration.

- **Health Check Failures**:
  - Review the logs for detailed error messages.
  - Ensure all dependencies (e.g., database, Redis) are available. <br><br>


## ✅ Conclusion

This PoC highlights the potential of .NET Aspire in building robust and scalable distributed systems. It serves as a foundation for developing production-ready applications with advanced monitoring and diagnostics capabilities.
