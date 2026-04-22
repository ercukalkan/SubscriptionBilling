using SubscriptionBilling.API.Endpoints;
using SubscriptionBilling.Application;
using SubscriptionBilling.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapCustomerEndpoints();
app.MapSubscriptionEndpoints();
app.MapInvoiceEndpoints();

app.Run();
