$conn = "Host=localhost;Port=5432;Database=vet_clinic;Username=postgres;Password=postgres"

dotnet ef dbcontext scaffold $conn `
    Npgsql.EntityFrameworkCore.PostgreSQL `
    --output-dir Models `
    --context-dir Data `
    --context AppDbContext `
    --project src/VetClinic.Infrastructure `
    --startup-project src/VetClinic.Api `
    --no-onconfiguring `
    --force