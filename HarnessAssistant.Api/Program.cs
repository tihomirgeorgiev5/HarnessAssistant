using HarnessAssistant.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var requests = new List<CustomerRequest>
{
    new CustomerRequest(
        Id: 1,
        From: "john.doe@example.com",
        Subject: "Test Request",
        Body: "This is a test request.",
        ReceivedAt: DateTime.UtcNow,
        Status: RequestStatus.New),


        new CustomerRequest (
        Id:2,
        From: "jane.smith@example.com",
        Subject: "Another Test Request",
        Body: "This is another test request.",
        ReceivedAt: DateTime.UtcNow,
        Status: RequestStatus.NeedsReview),
};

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
    return requests;

})
.WithName("GetRequests");

app.MapGet("/api/requests/{id}", (int id) =>
{
    var request = requests.FirstOrDefault(r => r.Id == id);
    if (request is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(request);
})
.WithName("GetRequestById");

app.MapPost("/api/requests", (CustomerRequest newRequest) =>
{
    if (string.IsNullOrWhiteSpace(newRequest.From))
    {
        return Results.BadRequest("From is required");
    }

    if (string.IsNullOrWhiteSpace(newRequest.Subject))
    {
        return Results.BadRequest("Subject is required");
    }

    var newId = requests.Max(r => r.Id) + 1;
    var updatedRequest = newRequest with { Id = newId, ReceivedAt = DateTime.UtcNow, Status = RequestStatus.New };
    requests.Add(updatedRequest);
    return Results.Created($"/api/requests/{updatedRequest.Id}", updatedRequest);
})
    .WithName("CreateRequest");

app.Run();


