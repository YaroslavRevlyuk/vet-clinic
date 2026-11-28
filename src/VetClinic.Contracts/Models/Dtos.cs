namespace VetClinic.Contracts.Models;

// ================== ПИТОМЦЫ ==================
public class PetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public DateOnly? BirthDate { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string BreedName { get; set; } = string.Empty;
}

public class CreatePetDto
{
    public string Name { get; set; } = string.Empty;
    public decimal? Weight { get; set; }
    public DateOnly? BirthDate { get; set; }
    public int OwnerId { get; set; }
    public int? BreedId { get; set; }
}

// ================== ВЛАДЕЛЬЦЫ ==================
public class OwnerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
}

public class CreateOwnerDto
{
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Email { get; set; }
    public string Phone { get; set; } = string.Empty;
}

// ================== ПРИВИВКИ ПИТОМЦЕВ ==================
public class PetVaccinationDto
{
    public int Id { get; set; }
    public string PetName { get; set; } = string.Empty;
    public string VaccinationName { get; set; } = string.Empty;
    public DateOnly AdministeredAt { get; set; }
    public DateOnly? ExpiresAt { get; set; }
}

public class CreatePetVaccinationDto
{
    public int PetId { get; set; }
    public int VaccinationId { get; set; }
    public DateOnly AdministeredAt { get; set; }
}

// ================== СПРАВОЧНИКИ ==================
public class VetDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
}

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal? Price { get; set; }
}

public class BreedDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SpeciesName { get; set; } = string.Empty;
}

public class VaccinationDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int ValidityPeriodDays { get; set; }
}

// ================== ЗАПИСИ НА ПРИЕМ ==================
public class AppointmentDto
{
    public int Id { get; set; }
    public string PetName { get; set; } = string.Empty;
    public string VetName { get; set; } = string.Empty;
    public DateTime ScheduledAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CreateAppointmentDto
{
    public int PetId { get; set; }
    public int VetId { get; set; }
    public DateTime ScheduledAt { get; set; }
}

public class UpdatePetWeightDto
{
    public decimal? Weight { get; set; }
}