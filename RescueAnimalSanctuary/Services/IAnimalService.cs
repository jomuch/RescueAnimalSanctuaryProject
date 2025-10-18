using RescueAnimalSanctuary.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RescueAnimalSanctuary.Services
{
    public interface IAnimalService
    {
        Task<IEnumerable<Animal>> GetAllAnimalsAsync();
        Task<Animal?> GetAnimalByIdAsync(int id);
        Task<Animal?> GetAnimalByIdNoTrackingAsync(int id);
        Task AddAnimalAsync(Animal animal);
        Task UpdateAnimalAsync(Animal animal);
        Task DeleteAnimalAsync(int id);
        Task<IEnumerable<Diet>> GetAllDietsAsync();
        Task<IEnumerable<Animal>> GetTop5HeaviestAnimalsAsync();
    }
}