var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Bootstrap endpoint only; village features are not implemented yet.
app.MapGet("/health/live", () => Results.Ok(new { status = "alive" }));

app.Run();
