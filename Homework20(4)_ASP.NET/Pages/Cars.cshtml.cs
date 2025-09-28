using Homework20_4__ASP.NET.Models;
using Homework20_4__ASP.NET.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Homework20_4__ASP.NET.Pages
{
    public class CarsModel : PageModel
    {
        private readonly CarService _carService;

        public CarsModel(CarService carService)
        {
            _carService = carService;
        }

        [BindProperty]
        public List<Car> Cars { get; set; } = new List<Car>();

        public List<Car> CarList { get; set; } = new List<Car>();

        public void OnGet([FromQuery] List<string>? brand, [FromQuery] List<string>? model, [FromQuery] List<int>? year)
        {
            if (brand != null && model != null && year != null)
            {
                var newCars = brand.Zip(model, (b, m) => new { b, m })
                                   .Zip(year, (bm, y) => new Car { Brand = bm.b, Model = bm.m, Year = y });
                _carService.AddCars(newCars);
            }

            CarList = _carService.GetAll();
        }
        public IActionResult OnPost()
        {
            if (Cars.Any())
            {
                _carService.AddCars(Cars);
            }

            CarList = _carService.GetAll();
            return Page();
        }
    }
}
