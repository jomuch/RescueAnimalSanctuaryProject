using System.Collections.Generic;

namespace RescueAnimalSanctuary.Models
{
public class Diet
{
public int Id { get; set; }
public string Name { get; set; } = default!;
public ICollection<Animal> Animals { get; set; } = new List<Animal>();
}
}
