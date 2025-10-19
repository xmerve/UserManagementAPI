using UserManagementAPI.Services;
using UserManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "User Management API", 
        Version = "v1",
        Description = "A User Management API for TechHive Solutions internal tools",
        Contact = new() { Name = "TechHive Solutions API Team" }
    });
    
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Register services
builder.Services.AddScoped<UserService>();

// Add CORS policy for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add logging
builder.Services.AddLogging();

// Configure authentication tokens for demo purposes
builder.Services.Configure<List<string>>(builder.Configuration.GetSection("ValidTokens"));

var app = builder.Build();

// Configure the HTTP request pipeline in the correct order:
// 1. Error handling middleware first (catches all exceptions)
// 2. Authentication middleware next (validates tokens)
// 3. Logging middleware last (logs requests and responses)

// Step 1: Error handling middleware (MUST be first to catch all exceptions)
app.UseErrorHandling();

// Step 2: Authentication middleware (validates tokens before processing requests)
app.UseTokenAuthentication();

// Step 3: Enable Swagger in all environments for testing
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
});

// Step 4: Only redirect to HTTPS in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Step 5: Enable CORS
app.UseCors("AllowAll");

// Step 6: Authorization (ASP.NET Core built-in)
app.UseAuthorization();

// Step 7: Logging middleware (MUST be last to log all requests and responses)
app.UseRequestLogging();

// Step 8: Map controllers and endpoints
app.MapControllers();

// Add a simple health check endpoint
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

app.Run();
