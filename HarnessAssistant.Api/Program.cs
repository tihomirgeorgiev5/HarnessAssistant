using HarnessAssistant.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/health", () =>
{
    
    return new
    {
        status = "ok",
        time = DateTime.UtcNow
    };

})
.WithName("GetHealth");

app.MapGet("/api/requests", () =>
{
    return new[] { new CustomerRequest(
        Id: 1,
        From: "john.doe@example.com",
        Subject: "Test Request",
        Body: "This is a test request.",
        ReceivedAt: DateTime.UtcNow),

        new CustomerRequest(
        Id:2,
        From: "jane.smith@example.com",
        Subject: "Another Test Request",
        Body: "This is another test request.",
        ReceivedAt: DateTime.UtcNow                                 
    )};

})
 .WithName("GetRequests");

app.Run();


