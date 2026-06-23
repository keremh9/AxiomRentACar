using Axiom.BusinessLayer.Abstract;
using Axiom.DataAccessLayer.Repositories;
using Axiom.EntityLayer.Concrete;
using System.Collections.Generic;

namespace Axiom.BusinessLayer.Concrete
{
    public class CarManager : ICarService
    {
        GenericRepository<Car> _carDal = new GenericRepository<Car>();

        public void TAdd(Car car) { _carDal.Insert(car); }
        public void TDelete(Car car) { _carDal.Delete(car); }
        public void TUpdate(Car car) { _carDal.Update(car); }
        public List<Car> GetList() { return _carDal.GetList(); }
        public Car GetById(int id) { return _carDal.GetById(id); }
    }
}