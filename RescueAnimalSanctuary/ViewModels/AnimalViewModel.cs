using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RescueAnimalSanctuary.ViewModels
{
public class AnimalViewModel
{
public int Id { get; set; }
[Required, StringLength(100)] public string Name { get; set; } = default!;
[Required] public string Species { get; set; } = default!;
public string? Breed { get; set; }
[Required, Range(0, 50)] public int Age { get; set; }
[Required, Range(1, 2000)] public double Weight { get; set; }
[Required] public string Description { get; set; } = default!;
[Url] public string? ImageUrl { get; set; }
[Required, Display(Name = "Diet")] public int DietId { get; set; }
public IEnumerable<SelectListItem>? Diets { get; set; }
}
}
