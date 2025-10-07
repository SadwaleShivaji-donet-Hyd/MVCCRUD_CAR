using Microsoft.AspNetCore.Mvc;
using MVCCRUD_CAR.Models;
using MVCCRUD_CAR.Repository;

namespace MVCCRUD_CAR.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarRepository _carRepository;
        public CarController(ICarRepository repository)
        {
            _carRepository = repository;
        }
        public IActionResult Index()
        {
            var cars= _carRepository.GetAll();
            return View(cars);
        }
        public IActionResult Details(int id)
        {
            var cardetails=_carRepository.GetById(id);
            return View(cardetails);
        }
        //public IActionResult Create()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult Create(Car car)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _carRepository.AddCar(car);
        //      return  RedirectToAction(nameof(Index));
        //    }
        //    return View(car);
        //}

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Car car)
        {
            if (ModelState.IsValid)
            {
                _carRepository.AddCar(car);
                return RedirectToAction("Index");
            }
            return View(car);
        }
        public IActionResult Delete(int id) =>View(_carRepository.GetById(id));

        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            _carRepository.DeleteById(id);
            return RedirectToAction("Index");

        }
        public IActionResult Edit(int id)
        {
            var car= _carRepository.GetById(id);
            if(car==null)
            {
                return NoContent();
            }
            return View(car);
        }
        [HttpPost]
        public IActionResult Edit(int id, [Bind("Id,Name,Price")]Car car)
        {
            if (id != car.Id)
            {return NotFound();
            }
            if (ModelState.IsValid)
            {
                _carRepository.UpdateById(car);
                return RedirectToAction("Index");
            }
            return View(car);
        }


    }
}
