using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Appointment
{
    public int Id { get; set; }

    public int PetId { get; set; }

    public int VetId { get; set; }

    public DateTime ScheduledAt { get; set; }

    public string Status { get; set; } = null!;

    public string? Notes { get; set; }

    public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();

    public virtual Pet Pet { get; set; } = null!;

    public virtual Vet Vet { get; set; } = null!;
}
