using MVCCRUD_CAR.Models;

namespace MVCCRUD_CAR.Repository
{
    public interface ICarRepository
    {
        public IEnumerable<Car> GetAll();
        public Car GetById(int id);
        public void DeleteById(int id);
        public void UpdateById(Car car);
        public void AddCar(Car car);
    }
}
