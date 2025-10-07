using MVCCRUD_CAR.Models;
using System.Collections.Generic;

namespace MVCCRUD_CAR.Repository
{
    public class CarRepository : ICarRepository
    {
         static List<Car> _cars=new List<Car> {

            new Car { Id = 101, Name = "Suzuki", Price = 20000 },
            new Car { Id = 102, Name = "Maruti", Price = 25000 }
        };
        
        public void AddCar(Car car)
        {
            _cars.Add(car);
        }

        public void DeleteById(int id)
        {
            var deletecar=_cars.FirstOrDefault(x => x.Id == id);
            if (deletecar != null) {
               
                _cars.Remove(deletecar);
                }
           
        }

        public IEnumerable<Car> GetAll()
        {
            return _cars;
        }

        public Car GetById(int id)
        {
            return _cars.FirstOrDefault(x => x.Id == id);
            
        }

        public void UpdateById(Car car)
        {
            var carexist=_cars.FirstOrDefault(x=>x.Id==car.Id);
            if (carexist != null)
            {
                carexist.Price = car.Price;
                carexist.Name=car.Name;



            }
        }

    }
}
