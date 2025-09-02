using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Vehicle;

public class CarNpcStoreRental : BaseCarNpcStore
{
    [SerializeField] private float _minutesToDespawnInactiveCars = 5f;

    private List<CarController> CarControllers = new List<CarController>();

    public int stock;
    public CarType carType;


    public override bool CheckStock()
    {
        if (CarControllers.Count >= stock)
            DespawnInactiveCars();

        return CarControllers.Count < stock;
    }

    public void AddCar(CarController car)
    {
        CarControllers.Add(car);
    }

    public void RemoveCar(CarController car)
    {
        CarControllers.Remove(car);
    }

    public void DespawnInactiveCars()
    {
        float now = Runner.SimulationTime;

        List<CarController> sortedCars = CarControllers.Where(car => car.TimeOnExit > 0).OrderBy(car => car.TimeOnExit).ToList();

        foreach (CarController car in sortedCars)
        {
            if (car.IsValid() && now - car.TimeOnExit >= _minutesToDespawnInactiveCars * 60)
            {
                car.RPC_DestroyCar();
                return;
            }
        }
    }

}
