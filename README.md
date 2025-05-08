# ProductAspirePOC

## Prerequisites

Before implementing this PoC, ensure you have the following tools and configurations:

- **.NET SDK**: Version 8.0 or later.
- **Visual Studio**: Version 2022 or later with ASP.NET and web development workloads installed.
- **SQL Server**: For database operations.
- **Postman**: For API testing (optional).
- **Swagger**: Integrated for API documentation.

## About the PoC

This Proof of Concept (PoC) demonstrates the capabilities of the .NET Aspire framework in building distributed applications. It includes features like service discovery, resilience, health checks, and OpenTelemetry for monitoring and diagnostics.

## Why Use .NET Aspire

.NET Aspire is ideal for:

- Building scalable and resilient distributed systems.
- Simplifying service discovery and health monitoring.
- Integrating OpenTelemetry for observability.
- Accelerating development with pre-configured service defaults.

## Implementation Steps

1. **Clone the Repository**:
   ```bash
   git clone <repository-url>
   ```

2. **Set Up the Database**:
   - Update the connection string in `appsettings.json` under the `ProductAspirePOC.ApiService` project.
   - Run migrations to set up the database schema:
     ```bash
     dotnet ef database update --project ProductAspirePOC.ApiService
     ```

3. **Build the Solution**:
   Open the solution in Visual Studio and build it to restore dependencies and compile the projects.

4. **Run the Application**:
   - Start the `ProductAspirePOC.AppHost` project to initialize the distributed application.
   - Access the API via Swagger at `https://localhost:<port>/swagger`.

5. **Test the Application**:
   - Use Postman or Swagger to test the API endpoints.
   - Verify the web frontend by running the `ProductAspirePOC.Web` project.

## Configuration Details

- **Database**: Update the `DefaultConnection` string in `appsettings.json`.
- **Swagger**: Enabled in development mode for API testing.
- **Health Checks**: Accessible at `/health` and `/alive` endpoints in development mode.
- **OpenTelemetry**: Configure exporters in `appsettings.json` for telemetry data.

## Use Cases

- **E-commerce Platform**: Demonstrates product management and weather forecasting APIs.
- **Microservices Architecture**: Showcases integration between backend API and frontend web applications.
- **Monitoring and Diagnostics**: Uses OpenTelemetry for tracing and metrics.

## Troubleshooting

- **Database Connection Issues**:
  - Ensure SQL Server is running and the connection string is correct.
  - Check firewall settings if accessing a remote database.

- **Swagger Not Loading**:
  - Verify the application is running in development mode.
  - Check the `launchSettings.json` file for the correct environment configuration.

- **Health Check Failures**:
  - Review the logs for detailed error messages.
  - Ensure all dependencies (e.g., database) are available.

## Conclusion

This PoC highlights the potential of .NET Aspire in building robust and scalable distributed systems. It serves as a foundation for developing production-ready applications with advanced monitoring and diagnostics capabilities.