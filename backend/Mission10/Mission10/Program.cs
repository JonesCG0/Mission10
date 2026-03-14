using Microsoft.EntityFrameworkCore;
using Mission10.Data;

const string AllowFrontend = "AllowFrontend";

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// EF Core + SQLite
builder.Services.AddDbContext<BowlingLeagueContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("BowlingLeagueConnection")));

// Minimal OpenAPI (from new template)
builder.Services.AddOpenApi();

// CORS so React (http://localhost:5173) can call the API
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowFrontend, policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors(AllowFrontend);

app.UseAuthorization();

app.MapControllers();

app.Run();
