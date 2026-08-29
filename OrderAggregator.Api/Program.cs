using OrderAggregator.Api;
using OrderAggregator.Application;
using OrderAggregator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddApi(builder.Configuration)
    .AddApplication()
    .AddInfrastructureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

// app.UseAuthentication();
// app.UseAuthorization();
app.Run();
