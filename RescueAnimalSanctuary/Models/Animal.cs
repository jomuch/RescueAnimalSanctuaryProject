namespace RescueAnimalSanctuary.Models
{
public class Animal
{
public int Id { get; set; }
public string Name { get; set; } = default!;
public string Species { get; set; } = default!;
public string? Breed { get; set; }
public int Age { get; set; }
public double Weight { get; set; }
public string Description { get; set; } = default!;
public string? ImageUrl { get; set; }
public int DietId { get; set; }
public Diet Diet { get; set; } = default!;
}
}
