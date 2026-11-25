using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Pet
{
    public int Id { get; set; }

    public int OwnerId { get; set; }

    public int? BreedId { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    public decimal? Weight { get; set; }

    public string? Notes { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Breed? Breed { get; set; }

    public virtual Owner Owner { get; set; } = null!;

    public virtual ICollection<PetVaccination> PetVaccinations { get; set; } = new List<PetVaccination>();
}
