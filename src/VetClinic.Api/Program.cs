using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;
using VetClinic.Api.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
// Add services to the container.

builder.Services.AddControllers(options =>
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<BackupService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var backupService = scope.ServiceProvider.GetRequiredService<BackupService>();
    await backupService.CreateBackupAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Прогрев базы данных при старте
/*
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Просто дергаем базу, чтобы EF Core построил графы и кэш
    await db.Database.CanConnectAsync(); 
}
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // 1. Проверяем соединение
    await db.Database.CanConnectAsync(); 
    
    // 2. Делаем реальный запрос, чтобы EF Core построил кэш моделей
    var dummy = await db.Pets.Take(1).ToListAsync(); 
}*/

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // 1. Прогреваем БД
    await db.Database.CanConnectAsync();
    var dummy = await db.Pets.Take(1).ToListAsync();

    // 2. Прогреваем HTTP-пайплайн (стучимся сами в себя)
    try
    {
        using var client = new HttpClient();
        // Берем порт из настроек (у тебя это 5218)
        await client.GetAsync("http://localhost:5218/api/pets");
    }
    catch { /* Если не удалось - не страшно, значит сервер еще не поднялся */ }
}

app.Run();
