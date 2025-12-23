using InboxEngine.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ASP.NET Core will automatically inject the logger.
builder.Services.AddLogging();

// Register IPriorityScoringService with PriorityScoringService implementation.
builder.Services.AddScoped<IPriorityScoringService, PriorityScoringService>();


// Configure CORS to allow requests from your frontend
// Common frontend URLs: http://localhost:3000, http://127.0.0.1:5500, http://localhost:5500
// Make sure to allow any header and any method
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Enable CORS middleware here (must be before other middleware like UseAuthorization)
app.UseCors("AllowFrontend");

// Only use HTTPS redirection in production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
