using TravelAgency.Web.Configuration;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------

var services = builder.Services;

// Configure DB
// Пароль в appsettings.json не хранится: он лежит в user secrets (см. README)
var connectionString = builder.Configuration.GetConnectionString("TravelAgencyDbContext");

services.AddDataBase(connectionString ?? "");
services.AddRepositories();
services.AddManagers();
services.AddExceptionHandling();
services.AddControllers();
services.AddOpenApi();

// ----------------------------

var app = builder.Build();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.UseDataBase();

app.Run();
