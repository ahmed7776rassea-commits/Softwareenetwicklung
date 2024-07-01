using Microsoft.EntityFrameworkCore;
using Materialien_Datenbank.Server.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<nachhaltigkeit_materialdatenbankContext>(
    options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);
var app = builder.Build();

// Serve default files (like index.html)
app.UseDefaultFiles();
// Serve static files (like CSS, JS, images)
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable authorization middleware (if you have any authorization setup)
app.UseAuthorization();

// Map controller routes
app.MapControllers();

// Fallback to index.html for SPA routing
app.MapFallbackToFile("/index.html");

// Run the application
app.Run();
