
using Microsoft.EntityFrameworkCore;
using StudyBeeAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add controllers to handle API requests.
builder.Services.AddControllers();

// Configure Entity Framework Core with SQL Server.
builder.Services.AddDbContext<StudyBeeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Allow communication with the React frontend.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add OpenAPI services.
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<StudyBeeDbContext>();
    await context.Database.MigrateAsync();
    await StudyBeeAPI.Data.MCQSeed.SeedAsync(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Enable CORS for React frontend.
app.UseCors("ReactPolicy");

// Enable authorization middleware.
app.UseAuthorization();

// Map API controller routes.
app.MapControllers();

// Start the application.
app.Run();
