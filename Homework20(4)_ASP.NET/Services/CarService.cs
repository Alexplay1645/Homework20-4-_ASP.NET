using Homework20_4__ASP.NET.Models;

namespace Homework20_4__ASP.NET.Services
{
    public class CarService
    {
        private readonly List<Car> _cars = new List<Car>();

        public List<Car> GetAll() => _cars;

        public void AddCars(IEnumerable<Car> cars)
        {
            _cars.AddRange(cars);
        }

        public void Clear() => _cars.Clear();
    }
}
