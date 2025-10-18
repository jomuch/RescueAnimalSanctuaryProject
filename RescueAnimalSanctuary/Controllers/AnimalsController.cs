using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RescueAnimalSanctuary.Models;
using RescueAnimalSanctuary.Services;
using RescueAnimalSanctuary.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace RescueAnimalSanctuary.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly IAnimalService _animalService;
        private readonly ILogger<AnimalsController> _logger;

        public AnimalsController(IAnimalService animalService, ILogger<AnimalsController> logger)
        {
            _animalService = animalService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var animals = await _animalService.GetAllAnimalsAsync();
            return View(animals);
        }

        public async Task<IActionResult> Details(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        public async Task<IActionResult> Create()
        {
            var diets = await _animalService.GetAllDietsAsync();
            var viewModel = new AnimalViewModel
            {
                Diets = diets.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnimalViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var animal = new Animal { Name = vm.Name, Species = vm.Species, Breed = vm.Breed, Age = vm.Age, Weight = vm.Weight, Description = vm.Description, ImageUrl = vm.ImageUrl, DietId = vm.DietId };
                await _animalService.AddAnimalAsync(animal);
                _logger.LogInformation("New animal (ID: {AnimalId}) assigned diet (ID: {DietId}) on creation.", animal.Id, animal.DietId);
                return RedirectToAction(nameof(Index));
            }
            var diets = await _animalService.GetAllDietsAsync();
            vm.Diets = diets.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name });
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null) return NotFound();
            var diets = await _animalService.GetAllDietsAsync();
            var vm = new AnimalViewModel { Id = animal.Id, Name = animal.Name, Species = animal.Species, Breed = animal.Breed, Age = animal.Age, Weight = animal.Weight, Description = animal.Description, ImageUrl = animal.ImageUrl, DietId = animal.DietId, Diets = diets.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name }) };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AnimalViewModel vm)
        {
            if (id != vm.Id) return NotFound();
            if (ModelState.IsValid)
            {
                var originalAnimal = await _animalService.GetAnimalByIdNoTrackingAsync(id);
                if (originalAnimal == null) return NotFound();

                var animalToUpdate = new Animal { Id = vm.Id, Name = vm.Name, Species = vm.Species, Breed = vm.Breed, Age = vm.Age, Weight = vm.Weight, Description = vm.Description, ImageUrl = vm.ImageUrl, DietId = vm.DietId };

                await _animalService.UpdateAnimalAsync(animalToUpdate);

                if (originalAnimal.DietId != animalToUpdate.DietId)
                {
                    _logger.LogInformation("Animal (ID: {AnimalId}) diet changed from (ID: {OldDietId}) to (ID: {NewDietId}).", animalToUpdate.Id, originalAnimal.DietId, animalToUpdate.DietId);
                }
                return RedirectToAction(nameof(Index));
            }
            var diets = await _animalService.GetAllDietsAsync();
            vm.Diets = diets.Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name });
            return View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null) return NotFound();
            return View(animal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _animalService.DeleteAnimalAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Heaviest()
        {
            var animals = await _animalService.GetTop5HeaviestAnimalsAsync();
            return View(animals);
        }
    }
}