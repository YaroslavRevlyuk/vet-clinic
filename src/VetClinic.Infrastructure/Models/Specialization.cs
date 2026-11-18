using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Specialization
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public virtual ICollection<Vet> Vets { get; set; } = new List<Vet>();
}
