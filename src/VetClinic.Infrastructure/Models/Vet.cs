using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Vet
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int? SpecializationId { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    public virtual Specialization? Specialization { get; set; }
}
