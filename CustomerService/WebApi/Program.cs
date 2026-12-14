using Microsoft.EntityFrameworkCore;
using Persistence.Contexts;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddDbContext<CustomerDbContext>(options => options.UseNpgsql
(builder.Configuration.GetConnectionString("CustomerDbConnection"), npgsql => 
{
    npgsql.MigrationsAssembly(typeof(CustomerDbContext).Assembly.FullName);

}).UseSnakeCaseNamingConvention()
);

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
