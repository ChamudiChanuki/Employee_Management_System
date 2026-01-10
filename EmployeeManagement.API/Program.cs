using EmployeeManagement.Application.Interfaces;
using EmployeeManagement.Application.Services;
using EmployeeManagement.Infrastructure.Cosmos;
using EmployeeManagement.Infrastructure.Repositories;
using Microsoft.Azure.Cosmos;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("react", p =>
        p.WithOrigins("http://localhost:5173")
         .AllowAnyHeader()
         .AllowAnyMethod()
    );
});

// Bind Cosmos options
builder.Services.Configure<CosmosOptions>(builder.Configuration.GetSection("Cosmos"));
var cosmosOpt = builder.Configuration.GetSection("Cosmos").Get<CosmosOptions>();

// CosmosClient as Singleton
builder.Services.AddSingleton(_ => new CosmosClient(cosmosOpt!.Endpoint, cosmosOpt.Key));

// DI registrations
builder.Services.AddScoped<IEmployeeRepository, CosmosEmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();

// Initialize DB + container automatically
builder.Services.AddSingleton<CosmosDbInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("react");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Create DB/Container if not exists
using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<CosmosDbInitializer>();
    await initializer.InitializeAsync();
}


app.Run();
