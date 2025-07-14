using EStore.Services;
using EStore.Startup;
using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Default Services

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();

// CORS Configuration - Add this BEFORE building the app
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(origin => true); // Allow any origin during development
    });
});

// Our App Specific Services are defined through this wrapper method

builder.Services.AddCustomServices(builder.Configuration);

// Logging

builder.Services.AddLogging(builder =>
{
    builder.AddConsole()
           .SetMinimumLevel(LogLevel.Debug);  
});

// Migrations using Fluent Migrator 

builder.Services.AddFluentMigratorCore()
    .ConfigureRunner(runner => runner
        .AddSqlServer()  // Database Provider
        .WithGlobalConnectionString(connectionString)
        .ScanIn(AppDomain.CurrentDomain.GetAssemblies()).For.Migrations())  // Scan for migrations in the current assembly
    .AddLogging(lb => lb.AddFluentMigratorConsole());

builder.WebHost.UseUrls("http://0.0.0.0:5000");

var app = builder.Build();

// Run migrations on startup

using (var scope = app.Services.CreateScope())
{
    var migrationService = scope.ServiceProvider.GetRequiredService<MigrationExtension>();
    migrationService.EnsureDatabaseExists(connectionString);
    migrationService.RunMigrations();  
}

// Call Seed
await Seed.SeedData(app.Services);

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseCors("AllowReactApp");
}
else
{
    app.UseCors(policy => policy
        .WithOrigins("http://localhost:3000", "https://localhost:3000") // or your production frontend URLs
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());

}


app.UseAuthentication();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "StaticFiles/images")),
    RequestPath = "/images" // URL prefix for static files
});

app.UseRouting();

app.UseAuthorization();

app.UseAuthorization();

app.MapControllers();

app.Run();

