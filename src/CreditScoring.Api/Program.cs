using CreditScoring.Application.Interfaces;
using CreditScoring.Application.Models;
using CreditScoring.Application.Services;
using CreditScoring.Infrastructure.Persistence;
using CreditScoring.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

const string SwaggerUiHtml = @"<!DOCTYPE html>
<html lang=""en"">
<head>
  <meta charset=""UTF-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
  <title>CreditScoring API - Swagger UI</title>
  <link rel=""stylesheet"" href=""https://unpkg.com/swagger-ui-dist@5/swagger-ui.css"" />
</head>
<body>
  <div id=""swagger-ui""></div>
  <script src=""https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js""></script>
  <script>
    window.onload = () => {
      SwaggerUIBundle({
        url: '/openapi/v1.json',
        dom_id: '#swagger-ui'
      });
    };
  </script>
</body>
</html>";

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ILoanRequestRepository, LoanRequestRepository>();
builder.Services.AddScoped<IScoringService, ScoringService>();
builder.Services.AddScoped<ILoanRequestService, LoanRequestService>();
builder.Services.AddScoped<ILoanRequestValidator, LoanRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/v1.json");
    app.MapGet("/swagger", () => Results.Text(SwaggerUiHtml, "text/html"));

    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}

app.UseHttpsRedirection();

var loanRequests = app.MapGroup("/loan-requests")
    .WithTags("LoanRequests");

loanRequests.MapGet("/", async (ILoanRequestService service, CancellationToken cancellationToken) =>
{
    var items = await service.ListAsync(cancellationToken);
    return Results.Ok(items);
});

loanRequests.MapGet("/{id:int}", async (int id, ILoanRequestService service, CancellationToken cancellationToken) =>
{
    var item = await service.GetByIdAsync(id, cancellationToken);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

loanRequests.MapPost("/", async (LoanRequestCreateDto dto, ILoanRequestService service, ILoanRequestValidator validator, CancellationToken cancellationToken) =>
{
    var errors = validator.Validate(dto);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var created = await service.CreateAsync(dto, cancellationToken);
    return Results.Created($"/loan-requests/{created.Id}", created);
});

loanRequests.MapPut("/{id:int}", async (int id, LoanRequestUpdateDto dto, ILoanRequestService service, ILoanRequestValidator validator, CancellationToken cancellationToken) =>
{
    var errors = validator.Validate(dto);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var updated = await service.UpdateAsync(id, dto, cancellationToken);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
});

loanRequests.MapDelete("/{id:int}", async (int id, ILoanRequestService service, CancellationToken cancellationToken) =>
{
    var deleted = await service.DeleteAsync(id, cancellationToken);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();
