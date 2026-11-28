using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Api.Services;

public class BackupService
{
    private readonly AppDbContext _db;

    public BackupService(AppDbContext db)
    {
        _db = db;
    }

    public async Task CreateBackupAsync()
    {
        try
        {
            var backupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
            if (!Directory.Exists(backupDir))
            {
                Directory.CreateDirectory(backupDir);
            }

            var backupFile = Path.Combine(backupDir, $"backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.sql");
            char q = (char)34;

            var sb = new StringBuilder();
            sb.AppendLine("-- Резервная копия БД VetClinic (Структура + Данные)");
            sb.AppendLine($"-- Дата создания: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("-- 1. СТРУКТУРА БАЗЫ ДАННЫХ");
            sb.AppendLine(_db.Database.GenerateCreateScript());
            sb.AppendLine();
            sb.AppendLine("-- 2. ДАННЫЕ ТАБЛИЦ");

            var orderedEntities = GetOrderedEntityTypes();
            var connection = _db.Database.GetDbConnection();
            bool wasClosed = connection.State == ConnectionState.Closed;
            if (wasClosed)
            {
                await connection.OpenAsync();
            }

            try
            {
                foreach (var entityType in orderedEntities)
                {
                    await ExportEntityDataAsync(connection, entityType, sb, q);
                }
            }
            finally
            {
                if (wasClosed)
                {
                    await connection.CloseAsync();
                }
            }

            await File.WriteAllTextAsync(backupFile, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"[БЭКАП] Полный дамп (структура + данные) сохранён: {backupFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[БЭКАП] Ошибка: {ex.Message}");
        }
    }
    private async Task ExportEntityDataAsync(
        System.Data.Common.DbConnection connection,
        IEntityType entityType,
        StringBuilder sb,
        char q)
    {
        var tableName = entityType.GetTableName();
        if (string.IsNullOrEmpty(tableName)) return;

        var schema = entityType.GetSchema();
        var fullTableName = string.IsNullOrEmpty(schema)
            ? $"{q}{tableName}{q}"
            : $"{q}{schema}{q}.{q}{tableName}{q}";

        var storeObject = StoreObjectIdentifier.Table(tableName, schema);
        var columns = entityType.GetProperties()
            .Select(p => new { Property = p, ColumnName = p.GetColumnName(storeObject) })
            .Where(x => !string.IsNullOrEmpty(x.ColumnName))
            .ToList();

        if (columns.Count == 0) return;

        var colNamesSql = string.Join(", ", columns.Select(c => $"{q}{c.ColumnName}{q}"));

        using var cmd = connection.CreateCommand();
        cmd.CommandText = $"SELECT {colNamesSql} FROM {fullTableName};";

        using var reader = await cmd.ExecuteReaderAsync();
        bool hasRows = false;

        while (await reader.ReadAsync())
        {
            if (!hasRows)
            {
                sb.AppendLine($"-- Данные таблицы {fullTableName}");
                hasRows = true;
            }

            var values = new List<string>(columns.Count);
            for (int i = 0; i < columns.Count; i++)
            {
                values.Add(FormatSqlValue(reader.GetValue(i)));
            }

            sb.AppendLine($"INSERT INTO {fullTableName} ({colNamesSql}) VALUES ({string.Join(", ", values)});");
        }

        if (hasRows)
        {
            sb.AppendLine();
        }
    }

    private List<IEntityType> GetOrderedEntityTypes()
    {
        var allTypes = _db.Model.GetEntityTypes()
            .Where(t => !t.IsOwned() && t.GetTableName() != null)
            .Distinct()
            .ToList();

        var visited = new HashSet<IEntityType>();
        var result = new List<IEntityType>();

        foreach (var type in allTypes)
        {
            VisitEntity(type, allTypes, visited, result);
        }

        return result;
    }

    private static void VisitEntity(
        IEntityType type,
        List<IEntityType> allTypes,
        HashSet<IEntityType> visited,
        List<IEntityType> result)
    {
        if (!visited.Add(type)) return;

        foreach (var fk in type.GetForeignKeys())
        {
            if (fk.PrincipalEntityType != type && allTypes.Contains(fk.PrincipalEntityType))
            {
                VisitEntity(fk.PrincipalEntityType, allTypes, visited, result);
            }
        }

        result.Add(type);
    }

    private static string FormatSqlValue(object? value)
    {
        if (value == null || value == DBNull.Value) return "NULL";

        return value switch
        {
            string s => $"'{s.Replace("'", "''")}'",
            bool b => b ? "TRUE" : "FALSE",
            DateTime dt => $"'{dt:yyyy-MM-dd HH:mm:ss}'",
            DateOnly d => $"'{d:yyyy-MM-dd}'",
            TimeOnly t => $"'{t:HH:mm:ss}'",
            DateTimeOffset dto => $"'{dto:yyyy-MM-dd HH:mm:ss zzz}'",
            decimal dec => dec.ToString(CultureInfo.InvariantCulture),
            double dbl => dbl.ToString(CultureInfo.InvariantCulture),
            float flt => flt.ToString(CultureInfo.InvariantCulture),
            Guid g => $"'{g}'",
            byte[] bytes => $"'{Convert.ToHexString(bytes)}'",
            _ => value.ToString() ?? "NULL"
        };
    }
}
