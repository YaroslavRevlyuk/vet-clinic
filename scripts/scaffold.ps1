@echo off
setlocal

if "%PGPASSWORD%"=="" (
    echo Задай переменную окружения PGPASSWORD перед запуском.
    exit /b 1
)

dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=vet_clinic;Username=postgres;Password=%PGPASSWORD%" ^
    Npgsql.EntityFrameworkCore.PostgreSQL ^
    --output-dir Models ^
    --context-dir Data ^
    --context AppDbContext ^
    --project src/VetClinic.Infrastructure ^
    --startup-project src/VetClinic.Api ^
    --no-onconfiguring ^
    --force