using Microsoft.EntityFrameworkCore;
using RescueAnimalSanctuary.Models;

namespace RescueAnimalSanctuary.Data
{
public class SanctuaryDbContext : DbContext
{
public SanctuaryDbContext(DbContextOptions<SanctuaryDbContext> options) : base(options) { }

public DbSet<Animal> Animals { get; set; }
public DbSet<Diet> Diets { get; set; }

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
base.OnModelCreating(modelBuilder);

modelBuilder.Entity<Diet>().HasData(
new Diet { Id = 1, Name = "Carnivore" },
new Diet { Id = 2, Name = "Omnivore" },
new Diet { Id = 3, Name = "Herbivore" }
);

modelBuilder.Entity<Animal>().HasData(
new Animal { Id = 1, Name = "Leo", Species = "Lion", Breed = "African Lion", Age = 5, Weight = 420.5, Description = "Majestic king of the savannah.", DietId = 1, ImageUrl = "" },
new Animal { Id = 2, Name = "Shere Khan", Species = "Tiger", Breed = "Bengal Tiger", Age = 8, Weight = 500.0, Description = "A powerful and solitary hunter.", DietId = 1, ImageUrl = "" },
new Animal { Id = 3, Name = "Baloo", Species = "Bear", Breed = "Grizzly Bear", Age = 10, Weight = 600.2, Description = "A friendly and gentle giant.", DietId = 2, ImageUrl = "" },
new Animal { Id = 4, Name = "Wally", Species = "Alligator", Breed = "American Alligator", Age = 15, Weight = 550.8, Description = "A patient predator of the swamp.", DietId = 1, ImageUrl = "" },
new Animal { Id = 5, Name = "Abu", Species = "Monkey", Breed = "Capuchin", Age = 3, Weight = 8.7, Description = "A clever and mischievous primate.", DietId = 3, ImageUrl = "" }
);
}
}
}
