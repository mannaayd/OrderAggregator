using OrderAggregator.Api;
using OrderAggregator.Application;
using OrderAggregator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services
    .AddApi()
    .AddApplication()
    .AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// app.UseAuthentication();
// app.UseAuthorization();
app.Run();
