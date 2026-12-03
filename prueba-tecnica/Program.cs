using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Data;
using prueba_tecnica.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddScoped<MaintenanceRequestService>();
builder.Services.AddScoped<PropertyService>();
builder.Services.AddScoped<TenantService>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();

// Apply migrations and initialize seed data.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await context.Database.MigrateAsync();

    await SeedData.InitializeAsync(context);
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
