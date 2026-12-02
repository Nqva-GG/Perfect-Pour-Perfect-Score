using BaristaTrainer3D;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<ProgressionManager>();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/state", (ProgressionManager manager) =>
{
    return Results.Ok(manager.GetDashboardState());
});

app.MapPost("/api/customer/next", (ProgressionManager manager) =>
{
    manager.NextCustomer();
    return Results.Ok(manager.GetDashboardState());
});

app.MapPost("/api/brew", (BrewSubmission submission, ProgressionManager manager) =>
{
    var result = manager.ProcessBrew(submission);
    return Results.Ok(new
    {
        Result = result,
        State = manager.GetDashboardState()
    });
});

app.MapPost("/api/grant", (ProgressionManager manager) =>
{
    var newBalance = manager.ClaimTrainingGrant();
    return Results.Ok(new
    {
        Balance = newBalance,
        State = manager.GetDashboardState()
    });
});

Console.WriteLine("=====================================================================");
Console.WriteLine("  PERFECT POUR, PERFECT SCORE - UPDATE 3 LIVE 3D TELEMETRY & ART     ");
Console.WriteLine("  Open the forwarded browser URL to start your Barista Academy!      ");
Console.WriteLine("=====================================================================");

app.Run();
