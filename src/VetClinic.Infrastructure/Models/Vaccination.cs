using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Vaccination
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public int ValidityPeriodDays { get; set; }

    public virtual ICollection<PetVaccination> PetVaccinations { get; set; } = new List<PetVaccination>();
}
