using Microsoft.EntityFrameworkCore;
using RescueAnimalSanctuary.Data;
using RescueAnimalSanctuary.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace RescueAnimalSanctuary.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly SanctuaryDbContext _context;

        public AnimalService(SanctuaryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Animal>> GetAllAnimalsAsync()
        {
            return await _context.Animals.Include(a => a.Diet).ToListAsync();
        }

        public async Task<Animal?> GetAnimalByIdAsync(int id)
        {
            return await _context.Animals.Include(a => a.Diet).FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Animal?> GetAnimalByIdNoTrackingAsync(int id)
        {
            return await _context.Animals
            .AsNoTracking()
            .Include(a => a.Diet)
            .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAnimalAsync(Animal animal)
        {
            _context.Animals.Add(animal);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAnimalAsync(Animal animal)
        {
            _context.Animals.Update(animal);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAnimalAsync(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null)
            {
                _context.Animals.Remove(animal);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Diet>> GetAllDietsAsync()
        {
            return await _context.Diets.ToListAsync();
        }

        public async Task<IEnumerable<Animal>> GetTop5HeaviestAnimalsAsync()
        {
            return await _context.Animals
            .FromSqlRaw("EXEC get_top_5_heaviest_animals")
            .ToListAsync();
        }
    }
}