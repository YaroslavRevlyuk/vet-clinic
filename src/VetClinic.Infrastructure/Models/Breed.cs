using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Breed
{
    public int Id { get; set; }

    public int SpeciesId { get; set; }

    public string Name { get; set; } = null!;

    public string? SizeCategory { get; set; }

    public decimal? AvgWeightMin { get; set; }

    public decimal? AvgWeight { get; set; }

    public decimal? AvgWeightMax { get; set; }

    public decimal? AvgLifespanYears { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();

    public virtual Species Species { get; set; } = null!;
}
