using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Api.Services;

public class BackupService
{
    private readonly AppDbContext _db;

    public BackupService(AppDbContext db)
    {
        _db = db;
    }

    // Метод, который вызывается при старте
    public async Task CreateBackupAsync()
    {
        try
        {
            var backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
            if (!Directory.Exists(backupDir)) Directory.CreateDirectory(backupDir);

            var backupFile = Path.Combine(backupDir, $"backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.sql");

            // Используем встроенную возможность EF Core генерировать SQL-скрипт всей базы
            var script = _db.Database.GenerateCreateScript();

            // Записываем скрипт в файл
            await File.WriteAllTextAsync(backupFile, script);

            Console.WriteLine($"[БЭКАП] Структура БД сохранена: {backupFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[БЭКАП] Ошибка: {ex.Message}");
        }
    }
}