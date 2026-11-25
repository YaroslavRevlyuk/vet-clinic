using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class PetVaccination
{
    public int Id { get; set; }

    public int PetId { get; set; }

    public int VaccinationId { get; set; }

    public DateOnly AdministeredAt { get; set; }

    public DateOnly? ExpiresAt { get; set; }

    public virtual Pet Pet { get; set; } = null!;

    public virtual Vaccination Vaccination { get; set; } = null!;
}
