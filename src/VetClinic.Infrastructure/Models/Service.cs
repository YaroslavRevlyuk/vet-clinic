using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Service
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    public decimal? Price { get; set; }

    public int? DurationMinutes { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();

    public virtual ServiceCategory Category { get; set; } = null!;
}
