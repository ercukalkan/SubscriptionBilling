using Microsoft.OpenApi.Models;
using SubscriptionBilling.API.Endpoints;
using SubscriptionBilling.Application;
using SubscriptionBilling.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Subscription Billing API",
        Version = "v1",
        Description = "A subscription billing system built with DDD and Clean Architecture."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Subscription Billing API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at root: https://localhost:{port}/
    });
}

app.UseHttpsRedirection();

app.MapCustomerEndpoints();
app.MapSubscriptionEndpoints();
app.MapInvoiceEndpoints();

app.Run();
