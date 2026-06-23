using Axiom.EntityLayer.Concrete;
using System.Collections.Generic;

namespace Axiom.BusinessLayer.Abstract
{
    public interface ICarService
    {
        void TAdd(Car car);
        void TDelete(Car car);
        void TUpdate(Car car);
        List<Car> GetList();
        Car GetById(int id);
    }
}