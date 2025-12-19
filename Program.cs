var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS for frontend
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => new { status = "healthy", timestamp = DateTime.UtcNow });

// Debitos endpoint with RDS connection
app.MapGet("/api/debitos", async () => 
{
    try 
    {
        // Get RDS connection from environment
        var rdsEndpoint = Environment.GetEnvironmentVariable("RDS_ENDPOINT");
        var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "galicia";
        var dbUser = Environment.GetEnvironmentVariable("DB_USER") ?? "admin";
        var dbPassword = Environment.GetEnvironmentVariable("DB_PASSWORD");
        
        if (string.IsNullOrEmpty(rdsEndpoint))
        {
            // Mock data if no RDS configured
            return new[]
            {
                new { id = 1, cuit = "20-12345678-9", importe = 1500.00, estado = "PENDIENTE", fecha = DateTime.Now.AddDays(-1) },
                new { id = 2, cuit = "20-87654321-0", importe = 2300.50, estado = "PROCESADO", fecha = DateTime.Now.AddDays(-2) },
                new { id = 3, cuit = "20-11111111-1", importe = 750.25, estado = "RECHAZADO", fecha = DateTime.Now.AddDays(-3) }
            };
        }
        
        // TODO: Add MySQL connection logic here
        // var connectionString = $"Server={rdsEndpoint};Database={dbName};Uid={dbUser};Pwd={dbPassword};";
        
        return new[]
        {
            new { id = 1, cuit = "20-12345678-9", importe = 1500.00, estado = "PENDIENTE", fecha = DateTime.Now.AddDays(-1), source = "RDS" },
            new { id = 2, cuit = "20-87654321-0", importe = 2300.50, estado = "PROCESADO", fecha = DateTime.Now.AddDays(-2), source = "RDS" }
        };
    }
    catch (Exception ex)
    {
        return new[] { new { error = ex.Message } };
    }
});

app.Run();
