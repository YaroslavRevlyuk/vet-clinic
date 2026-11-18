using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Species
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Breed> Breeds { get; set; } = new List<Breed>();
}
