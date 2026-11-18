using System;
using System.Collections.Generic;

namespace VetClinic.Infrastructure.Models;

public partial class Owner
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public string? Address { get; set; }

    public string? Email { get; set; }

    public string Phone { get; set; } = null!;

    public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();
}
