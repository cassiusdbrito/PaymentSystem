using PaymentSystem.Application.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddPaymentSystemServices();
builder.Services.AddPaymentSystemInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseSwaggerUI(c =>
{
    c.RoutePrefix = "docs";
    c.DocumentTitle = "Payment System API";
    c.SwaggerEndpoint("/openapi/v1.json", "Payment System API");
});

await app.RunAsync();